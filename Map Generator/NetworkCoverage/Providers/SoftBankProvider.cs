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
    internal sealed class SoftBankProvider : INetworkProvider
    {
        public string Id =>NetworkProviderId.SoftBank;
        public string DisplayName => "SoftBank";

        public ITileSource CreateTileSource()
        {
            const string tileset = "ServiceAreaMap_L09172125_N3417073929_FUT";
            const string version = "20260212000";
            return new SoftBankTileSource(tileset, version);
        }
    }
}
