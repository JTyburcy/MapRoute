using BruTile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator.NetworkCoverage.Abstractions
{
    internal interface INetworkProvider
    {
        string Id { get; }
        string DisplayName { get; }
        ITileSource CreateTileSource();
    }
}
