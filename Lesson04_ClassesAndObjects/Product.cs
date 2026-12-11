using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Product
    {

        public string Name { get; set; }

        private decimal _price;

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative.");
                }
                else
                {
                    _price = value;
                }
            }
        }

        public Product(string name)
        {
            Name = name;
        }



    }
}
