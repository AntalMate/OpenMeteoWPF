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
    }
}
