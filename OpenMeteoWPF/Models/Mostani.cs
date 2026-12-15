using System;
using System.Collections.Generic;
using System.Text;

namespace OpenMeteoWPF.Models
{
    // A "current" objektum tartalma: a mostani időjárás adatai
    public class Mostani
    {
        public double temperature_2m { get; set; }
        public double apparent_temperature { get; set; }
        public double relative_humidity_2m { get; set; }
        public double wind_speed_10m { get; set; }
        public double wind_direction_10m { get; set; }
    }
}