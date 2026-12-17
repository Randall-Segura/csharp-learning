using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson04_ClassesAndObjects
{
    internal class Student
    {
        public string Name { get; }
        private int _grade;
        public int Grade
        {
            get { return _grade; }

            set
            {
                if (value >= 0 && value <= 100)
                {
                    _grade = value;
                    
                }
                else
                {
                    Console.WriteLine("Grade must be between 0 and 100.");
                    
                }
            }
        }

        public Student(string name)
        {
            Name = name;
        }


        public bool HasPassed()
        {
            if (Grade >= 70)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
