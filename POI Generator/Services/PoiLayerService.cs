using MapRoute.POI_Generator.Assets;
using MapRoute.POI_Generator.Models;
using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.Tiling.Layers;
using Mapsui.UI.Wpf;
using Mapsui.Widgets.InfoWidgets;
using OpenTK.Windowing.Common.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.POI_Generator.Services
{
    internal class PoiLayerService : IPoiLayerService
    {
        private MapControl? _mapControl;
        private readonly IPoiIconProvider _iconProvider;
        private readonly Dictionary<PoiType, MemoryLayer> _poiLayers = new();
        private readonly Dictionary<PoiType, List<IFeature>> _poiFeatures = new();

        public PoiLayerService(IPoiIconProvider iconProvider)
        {
            _iconProvider = iconProvider;
        }

        public void AddPoi(PoiData poi)
        {
            if(_mapControl?.Map == null) 
                return;

            EnsurePoiLayers();

            // TEST VERSION !!!!!!!
            var m = SphericalMercator.FromLonLat(poi.Lon, poi.Lat);
            var f = new PointFeature(new MPoint(m.x, m.y));
            f["Type"] = poi.Type.ToString().ToUpperInvariant();
            f["Lat"] = poi.Lat;
            f["Lon"] = poi.Lon;
            f["OPERATOR"] = "SOFTBANK";
            f["NETWORK TYPE"] = "5G";
            f["SIGNAL BAR"] = "5/5";
            f["GPS"] = "5 SAT";
            // END TEST VERSION

            _poiFeatures[poi.Type].Add(f);
            _poiLayers[poi.Type].Features = _poiFeatures[poi.Type];
            _mapControl.Refresh();
        }

        public void Attach(MapControl mapControl)
        {
            _mapControl = mapControl;
        }

        public void EnsurePoiLayers()
        {
            if (_mapControl?.Map == null) return;
            if (_poiLayers.Count > 0) return;

            foreach (var type in Enum.GetValues<PoiType>())
            {
                var features = new List<IFeature>();
                _poiFeatures[type] = features;

                var layer = new MemoryLayer
                {
                    Name = $"POI_{type}",
                    Features = features,
                    Style = new StyleCollection
                    {
                        Styles =
                        {
                            CreateSmallCircleSymbol(),
                            _iconProvider.CreateIcon(type)
                        }
                    },
                    Enabled = true
                };

                _poiLayers[type] = layer;
                _mapControl.Map.Layers.Add(layer);
            }
        }

        public void FitToAllPois(double paddingFactor = 1.3)
        {
            if (_mapControl?.Map == null) return;
            if (_poiFeatures.Count == 0) return;

            var all = _poiFeatures.Values.SelectMany(x => x).ToList();
            if (all.Count == 0) return;

            MRect? rect = null;

            foreach (var f in all)
            {
                var p = f.Extent;
                if (p == null) continue;
                rect = rect == null ? p : rect.Join(p);
            }

            if (rect == null) return;

            var w = rect.Width * paddingFactor;
            var h = rect.Height * paddingFactor;
            var center = rect.Centroid;

            var padded = new MRect(
                center.X - w / 2,
                center.Y - h / 2,
                center.X + w / 2,
                center.Y + h / 2
            );

            _mapControl.Map.Navigator.ZoomToBox(padded);
            _mapControl.Refresh();
        }

        public void MapWidget(bool show)
        {
            if (_mapControl is null)
                return;

            if(show)
                _mapControl.Map.Widgets.Add(
                    new MapInfoWidget
                    (_mapControl.Map, l => l is not TileLayer)
                );
            else
                _mapControl.Map.Widgets.Clear();
        }

        public void SetPoiTypeVisible(PoiType type, bool visible)
        {
            if (_mapControl?.Map == null) 
                return;

            EnsurePoiLayers();

            if (_poiLayers.TryGetValue(type, out var layer))
            {
                layer.Enabled = visible;
                _mapControl.Refresh();
            }
        }

        public void ShowAll()
        {
            if(_mapControl?.Map == null)
                return;

            EnsurePoiLayers();

            foreach (var layer in _poiLayers.Values)
                layer.Enabled = true;

            _mapControl.Refresh();
        }

        public void ShowOnly(PoiType typeToShow)
        {
            if(_mapControl?.Map == null)
                return;

            EnsurePoiLayers();

            foreach (var layer in _poiLayers.Values)
                layer.Enabled = false;

            _mapControl.Refresh();
        }

        private static SymbolStyle CreateSmallCircleSymbol() => new()
        {
            SymbolType = SymbolType.Ellipse,
            SymbolScale = 0.2,
            Outline = new Pen(new Color(8, 8, 8)),
            Fill = null,
        };
    }
}
