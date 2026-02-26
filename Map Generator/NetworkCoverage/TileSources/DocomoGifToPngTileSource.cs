using BruTile;
using BruTile.Predefined;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;

namespace MapRoute.Map_Generator.NetworkCoverage.TileSources
{
    internal sealed class DocomoGifToPngTileSource : IHttpTileSource
    {
        public ITileSchema Schema { get; } = new GlobalSphericalMercator();
        public string Name { get; } = "DoCoMo";
        public Attribution Attribution { get; } = new Attribution("NTT DoCoMo Coverage");

        private const string Template =
            "https://servicearea.nttdocomo.co.jp/map/1020/0000000000000000/{z}/{x}/{z}_{x}_{y}.gif";

        public async Task<byte[]> GetTileAsync(HttpClient httpClient, TileInfo tileInfo, CancellationToken? cancellationToken)
        {
            try
            {
                var z = tileInfo.Index.Level;
                var x = tileInfo.Index.Col;
                var y = tileInfo.Index.Row;

                var url = Template
                    .Replace("{z}", z.ToString())
                    .Replace("{x}", x.ToString())
                    .Replace("{y}", y.ToString());

                var gifBytes = cancellationToken.HasValue
                    ? await httpClient.GetByteArrayAsync(url, cancellationToken.Value)
                    : await httpClient.GetByteArrayAsync(url);

                using var gifStream = new MemoryStream(gifBytes);
                using var img = Image.FromStream(gifStream);

                using var pngStream = new MemoryStream();
                img.Save(pngStream, ImageFormat.Png);

                return pngStream.ToArray();
            }
            catch
            {
                return TransparentTile.Png;
            }
        }
    }
}
