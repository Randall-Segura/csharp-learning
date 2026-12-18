using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Temperature
    {
        public double Celsius { get; set; }
        public double Fahrenheit => Celsius * 9 / 5 + 32;
    }
}
