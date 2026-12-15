using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace OpenMeteoWPF.Models
{
    public class Hetnapos
    {
        public Hetnapos(Hourly hourly)
        {
            Hourly = hourly;
        }

        public Hourly Hourly { get; set; }
    }
    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<double> rain { get; set; }
        public List<double> visibility { get; set; }
        public List<double> wind_speed_10m { get; set; }
        public List<double> wind_gusts_10m { get; set; }
        public List<double> soil_temperature_0cm { get; set; }
        public List<double> soil_temperature_6cm { get; set; }
        public List<double> soil_temperature_18cm { get; set; }
        public List<double> soil_temperature_54cm { get; set; }
    }
}