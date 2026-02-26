using BruTile;
using MapRoute.Map_Generator.NetworkCoverage.Abstractions;
using MapRoute.Map_Generator.NetworkCoverage.Core;

namespace MapRoute.Map_Generator.NetworkCoverage.Providers
{
    internal sealed class RakutenMobileProvider: INetworkProvider
    {
        public string Id => NetworkProviderId.Rakuten;
        public string DisplayName => "Rakuten Mobile";

        public ITileSource CreateTileSource()
        {
            return new TileSources.RmbWmsTileSource(
                name:"Rakuten 5G (WMS)",
                baseUrl: "https://area-map.rmb-ss.jp/5g",
                layers: "5g",
                update: "20240819"
            );
        }
    }
}
