using BruTile;
using BruTile.Predefined;
using System.Globalization;
using System.Net.Http;


namespace MapRoute.Map_Generator.NetworkCoverage.TileSources
{
    internal sealed class RmbWmsTileSource : IHttpTileSource
    {
        public ITileSchema Schema { get; } = new GlobalSphericalMercator();
        public string Name { get; }
        public Attribution Attribution { get; } = new Attribution("WMS Coverage");

        private readonly string _baseUrl;
        private readonly string _layers;
        private readonly string _update;

        private const double OriginShift = 20037508.342789244;
        private const int TileSize = 256;

        public RmbWmsTileSource(string name, string baseUrl, string layers, string update)
        {
            Name = name;
            _baseUrl = baseUrl.TrimEnd('/');
            _layers = layers;
            _update = update;
        }

        public Task<byte[]> GetTileAsync(HttpClient httpClient, TileInfo tileInfo, CancellationToken? cancellationToken)
        {
            var z = tileInfo.Index.Level;
            var x = tileInfo.Index.Col;
            var y = tileInfo.Index.Row;

            var initialRes = (2 * OriginShift) / TileSize;
            var res = initialRes / (1 << z);
            var tileMeters = TileSize * res;

            var minX = -OriginShift + x * tileMeters;
            var maxX = minX + tileMeters;

            var maxY = OriginShift - y * tileMeters;
            var minY = maxY - tileMeters;

            var bbox = string.Join(",",
                minX.ToString("G17", CultureInfo.InvariantCulture),
                minY.ToString("G17", CultureInfo.InvariantCulture),
                maxX.ToString("G17", CultureInfo.InvariantCulture),
                maxY.ToString("G17", CultureInfo.InvariantCulture)
            );

            var url =
                $"{_baseUrl}?REQUEST=GetMap" +
                $"&LAYERS={Uri.EscapeDataString(_layers)}" +
                $"&SRS=EPSG:3857" +
                $"&FORMAT=image/png" +
                $"&TRANSPARENT=TRUE" +
                $"&WIDTH={TileSize}&HEIGHT={TileSize}" +
                $"&BBOX={Uri.EscapeDataString(bbox)}" +
                $"&update={Uri.EscapeDataString(_update)}";

            return cancellationToken.HasValue
                ? httpClient.GetByteArrayAsync(url, cancellationToken.Value)
                : httpClient.GetByteArrayAsync(url);
        }
    }
}
