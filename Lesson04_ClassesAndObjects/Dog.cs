using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Dog
    {

        public string Name;
        public string Breed;


        public void Bark()
        {
            Console.WriteLine($"{Name} the {Breed} says: Woof!");
        }

    }
}
