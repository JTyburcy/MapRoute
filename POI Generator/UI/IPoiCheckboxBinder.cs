using MapRoute.POI_Generator.Models;
using System.Windows.Controls;

namespace MapRoute.POI_Generator.UI
{
    internal interface IPoiCheckboxBinder
    {
        IReadOnlyDictionary<CheckBox, PoiType> Map { get; }
        void Bind(Dictionary<CheckBox, PoiType> mapping);
        bool TryResolve(CheckBox cb, out PoiType type);
    }
}
