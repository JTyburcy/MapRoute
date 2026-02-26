using BruTile;
using MapRoute.Map_Generator.NetworkCoverage.Abstractions;
using MapRoute.Map_Generator.NetworkCoverage.Core;
using MapRoute.Map_Generator.NetworkCoverage.TileSources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator.NetworkCoverage.Providers
{
    internal sealed class KddiProvider : INetworkProvider
    {
        public string Id => NetworkProviderId.KDDI;
        public string DisplayName => "KDDI / AU";

        public ITileSource CreateTileSource()
        {
            // przykładowo: 5G_SUB6 na zielono
            return KddiTileSource.CreateTinted("5G_SUB6", "AU 5G SUB6", r: 0, g: 200, b: 120, alphaBoost: 1.5f);
        }
    }
}
