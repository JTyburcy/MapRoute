using BruTile;
using BruTile.Predefined;
using System.IO;
using System.Net.Http;


namespace MapRoute.Map_Generator.NetworkCoverage.TileSources
{
    internal sealed class TintPngHttpTileSource : IHttpTileSource
    {
        public ITileSchema Schema { get; } = new GlobalSphericalMercator();
        public string Name { get; }
        public Attribution Attribution { get; } = new Attribution("Coverage Overlay");

        private readonly Func<TileInfo, string> _urlBuilder;
        private readonly byte _r, _g, _b;
        private readonly float _alphaBoost;

        public TintPngHttpTileSource(string name, Func<TileInfo, string> urlBuilder, byte r, byte g, byte b, float alphaBoost = 1.3f)
        {
            Name = name;
            _urlBuilder = urlBuilder;
            _r = r; _g = g; _b = b;
            _alphaBoost = alphaBoost;
        }

        // Twoja wersja IHttpTileSource: GetTileAsync(HttpClient, TileInfo, CancellationToken?)
        public async Task<byte[]> GetTileAsync(HttpClient httpClient, TileInfo tileInfo, CancellationToken? cancellationToken)
        {
            try
            {
                var url = _urlBuilder(tileInfo);

                byte[] png = cancellationToken.HasValue
                    ? await httpClient.GetByteArrayAsync(url, cancellationToken.Value)
                    : await httpClient.GetByteArrayAsync(url);

                return TintPng(png, _r, _g, _b, _alphaBoost);
            }
            catch
            {
                return TransparentTile.Png;
            }
        }

        private static byte[] TintPng(byte[] inputPng, byte r, byte g, byte b, float alphaBoost)
        {
            using var ms = new MemoryStream(inputPng);
            using var bmp = new System.Drawing.Bitmap(ms);

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    var px = bmp.GetPixel(x, y);

                    if (px.A == 0) continue;

                    int boosted = (int)(px.A * alphaBoost);
                    if (boosted > 255) boosted = 255;

                    var newColor = System.Drawing.Color.FromArgb(
                        boosted,
                        r,
                        g,
                        b
                    );

                    bmp.SetPixel(x, y, newColor);
                }
            }

            using var outMs = new MemoryStream();
            bmp.Save(outMs, System.Drawing.Imaging.ImageFormat.Png);
            return outMs.ToArray();
        }
    }
}
