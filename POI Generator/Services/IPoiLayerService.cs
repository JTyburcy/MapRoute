using MapRoute.POI_Generator.Models;
using Mapsui.UI.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.POI_Generator.Services
{
    internal interface IPoiLayerService
    {
        void Attach(MapControl mapControl);

        void EnsurePoiLayers();

        void AddPoi(PoiData poi);

        void SetPoiTypeVisible(PoiType type, bool visible);

        void ShowOnly(PoiType typeToShow);

        void ShowAll();

        void FitToAllPois(double paddingFactor = 1.3);

        void MapWidget(bool show);
    }
}
