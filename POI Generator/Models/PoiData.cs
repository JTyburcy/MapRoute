using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapRoute.POI_Generator.Models
{
    public sealed record PoiData(PoiType Type, double Lat, double Lon, string? Label = null);
}
