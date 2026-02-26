using BruTile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator.NetworkCoverage.TileSources
{
    internal sealed class KddiTileSource
    {
        public static ITileSource CreateTinted(string layerKey, string name, byte r, byte g, byte b, float alphaBoost = 1.4f)
       => new TintPngHttpTileSource(
           name,
           urlBuilder: t => $"https://area.uqcom.jp/api3/{layerKey}/{t.Index.Level}/{t.Index.Col}/{t.Index.Row}.png",
           r: r, g: g, b: b,
           alphaBoost: alphaBoost
       );
    }
}
