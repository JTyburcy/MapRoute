using BruTile.Predefined;
using BruTile.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator.NetworkCoverage.TileSources
{
    internal sealed class SoftBankTileSource : HttpTileSource
    {
        public SoftBankTileSource(string tileset, string version)
            : base(new GlobalSphericalMercator(),
                  $"https://tiles.amap.mb.softbank.jp/{tileset}/{version}/{{z}}/{{y}}/{{x}}.png",
                  name: "SoftBank")
        {
        }
    }
}
