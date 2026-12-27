using System;
using System.Collections.Generic;
using System.Text;

namespace SensorTelemetry
{
    internal class SensorVerisi
    {
        public string Ad;
        public double Temp;
        //constructor
        public SensorVerisi(string Ad, double Temp)
        {
            this.Ad = Ad;
            this.Temp = Temp;
        }
    }
}
