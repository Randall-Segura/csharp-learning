using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Rectangle
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
    }
}
