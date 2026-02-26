using Mapsui.Tiling.Layers;
using Mapsui.UI.Wpf;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator
{
    internal interface IMap
    {

        Mapsui.Map MapProviderIni();

        TileLayer MapLayerSwitch(MapStyle style);
    }
}
