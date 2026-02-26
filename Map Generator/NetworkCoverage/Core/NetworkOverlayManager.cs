using MapRoute.Map_Generator.NetworkCoverage.Abstractions;
using Mapsui.Tiling.Layers;
using Mapsui.UI.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.Map_Generator.NetworkCoverage.Core
{
    internal sealed class NetworkOverlayManager
    {
        private readonly Mapsui.Map _map;
        private readonly string _layerName;
        private TileLayer? _netowkrCoverageLayer;
        private bool IsEnabled => _netowkrCoverageLayer != null;    

        public NetworkOverlayManager(MapControl map, string layerName = "NetworkCoverage")
        {
            _map = map.Map;
            _layerName = layerName; 
        }

        public void Disable()
        {
            var old = _map.Layers.FirstOrDefault(l => l.Name == _layerName);
            if (old != null) _map.Layers.Remove(old);
            _netowkrCoverageLayer = null;
        }

        public void EnableOrUpdate(INetworkProvider provider, double opacity = 0.35)
        {
            // usuń starą warstwę
            var old = _map.Layers.FirstOrDefault(l => l.Name == _layerName);
            if (old != null) _map.Layers.Remove(old);

            var source = provider.CreateTileSource();

            _netowkrCoverageLayer = new TileLayer(source)
            {
                Name = _layerName,
                Enabled = true,
                Opacity = opacity
            };

            // 0 = basemap, 1 = overlay
            var insertIndex = Math.Min(1, _map.Layers.Count);
            _map.Layers.Insert(insertIndex, _netowkrCoverageLayer);
        }
    }
}
