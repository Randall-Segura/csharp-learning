using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Rectangle
    {
       public double Width {get;}

       public double Height {get;}

       public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area()
        {
            double area = Width * Height;
            return area;
        }

        public double Perimeter()
        {
            double perimeter = 2 * (Width + Height);
            return perimeter;
        }


        public bool IsSquare()
        {
            if (Width == Height)
            {
                return true;
            }
            return false;
        }
    }
}
