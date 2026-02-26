using BruTile.Predefined;
using BruTile.Web;
using Mapsui;
using Mapsui.Projections;
using Mapsui.Tiling;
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

    internal class Map : IMap
    {
        private readonly string _crs = "EPSG:3857";


        public Mapsui.Map MapProviderIni()
        {
            var mapProvider = new Mapsui.Map { CRS = _crs };

            var tokyo = SphericalMercator.FromLonLat(139.6917, 35.6895);
            mapProvider.Layers.Add(Source(MapStyle.OpenStreetMapEnglish));
            mapProvider.Navigator.CenterOn(tokyo.x, tokyo.y);
            mapProvider.Navigator.ZoomTo(14);

            return mapProvider;
        }

        public TileLayer MapLayerSwitch(MapStyle style)
        {
            return Source(style);
        }



        private static TileLayer Source(MapStyle source, int opacity = 1)
        {
            TileLayer layerSource;



            switch (source)
            {
                case MapStyle.OpenStreetMapDefault:
                    // Def. Open Street Map Provider 
                    layerSource = OpenStreetMap.CreateTileLayer();
                    break;
                case MapStyle.OpenStreetTopographic:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://tile.opentopomap.org/{z}/{x}/{y}.png"
                        ));
                    break;
                case MapStyle.OpenFreeMap:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://tile.openfreemap.org/hydda/full/{z}/{x}/{y}.png"
                        ));
                    break;
                case MapStyle.GoogleMapsSatellite:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://www.google.com/maps/vt?lyrs=s@189&x={x}&y={y}&z={z}"
                        ));
                    break;
                case MapStyle.GoogleMaps:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://www.google.com/maps/vt?lyrs=r@189&x={x}&y={y}&z={z}"
                        ));
                    break;
                case MapStyle.GoogleMapsSatelliteHybrid:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://www.google.com/maps/vt?lyrs=y@189&x={x}&y={y}&z={z}"
                        ));
                    break;
                case MapStyle.GoogleMapsTerrain:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://www.google.com/maps/vt?lyrs=t@189&x={x}&y={y}&z={z}"
                        ));
                    break;
                case MapStyle.GoogleMapsRoads:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://www.google.com/maps/vt?lyrs=h@189&x={x}&y={y}&z={z}"
                        ));
                    break;
                case MapStyle.JapanMaps:
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://cyberjapandata.gsi.go.jp/xyz/std/{z}/{x}/{y}.png"
                        ));
                    break;
                default:
                    // Open Street Map Provider with English 
                    layerSource = new TileLayer(new HttpTileSource(
                        new GlobalSphericalMercator(),
                        "https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}.png",
                        ["a", "b", "c"]
                        ));

                    break;

            }

            layerSource.Opacity = opacity;
            layerSource.Name = "Base Map";

            return layerSource;
        }

    }

}
