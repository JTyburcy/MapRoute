using MapRoute.POI_Generator.Models;
using System.Windows.Controls;

namespace MapRoute.POI_Generator.UI
{
    public sealed class PoiCheckboxBinder : IPoiCheckboxBinder
    {
        private Dictionary<CheckBox, PoiType> _map = new();

        public IReadOnlyDictionary<CheckBox, PoiType> Map => _map;

        public void Bind(Dictionary<CheckBox, PoiType> mapping)
        {
            _map = mapping ?? new Dictionary<CheckBox, PoiType>();
        }

        public bool TryResolve(CheckBox cb, out PoiType type)
        {
            type = default;
            if (cb == null) return false;
            return _map.TryGetValue(cb, out type);
        }
    }
}
