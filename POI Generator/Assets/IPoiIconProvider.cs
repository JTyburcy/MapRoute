using MapRoute.POI_Generator.Models;
using Mapsui.Styles;

namespace MapRoute.POI_Generator.Assets
{
    /// <summary>Provides icon/image styles for specific POI types.</summary>
    internal interface IPoiIconProvider
    {
            ImageStyle CreateIcon(PoiType type);
    }
}
