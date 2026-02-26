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
    internal sealed class DocomoProvider : INetworkProvider
    {
        public string Id => NetworkProviderId.DoCoMo;
        public string DisplayName => "NTT DoCoMo";

        public ITileSource CreateTileSource() => new DocomoGifToPngTileSource();
    }
}
