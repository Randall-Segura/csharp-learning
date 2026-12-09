using System.Numerics;

namespace Lesson01_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =====================================================================
            // LESSON 1 - PART 1: Printing, variables, types and math
            // Write each exercise below its statement. Run with Ctrl + F5.
            // =====================================================================
            //
            // QUICK NOTES (read before starting)
            // - The program starts inside Main and runs top to bottom, line by line.
            // - Every instruction ends with a semicolon ;
            // - Console.WriteLine("text");  prints text and jumps to a new line.
            //   Console.Write("text");      prints text and stays on the same line.
            // - A variable is a named box that stores a value:
            //       type name = value;
            //       int age = 21;
            // - Basic types:
            //       int     -> whole numbers            42
            //       double  -> numbers with decimals    1.68
            //       decimal -> money (exact decimals)   19.99m   (needs the m)
            //       bool    -> true / false             true
            //       char    -> ONE character            'A'      (single quotes)
            //       string  -> text                     "Ana"    (double quotes)
            // - Joining text:
            //       "Hi " + name                 -> concatenation
            //       $"Hi {name}"                 -> interpolation (preferred in C#)
            // =====================================================================


            // ---------------------------------------------------------------------
            // Exercise 1 - WriteLine vs Write
            // a) Print these 3 lines using Console.WriteLine:
            //    Randall
            //    Universidad Fidelitas
            //    Software Engineering
            // b) Then print "Hello " and "World" using Console.Write twice.
            // Expected output:
            // Randall
            // Universidad Fidelitas
            // Software Engineering
            // Hello World
            // ---------------------------------------------------------------------

            Console.WriteLine("Randall");
            Console.WriteLine("Universidad Fidelitas");
            Console.WriteLine("Software Engineering");
            Console.Write("Hello ");
            Console.Write("World");
            Console.WriteLine();


            // ---------------------------------------------------------------------
            // Exercise 2 - Declaring variables + concatenation (+)
            // Declare one variable of each type:
            //   name (string) = "Ana"
            //   age (int) = 21
            //   height (double) = 1.68
            //   isStudent (bool) = true
            //   initial (char) = 'A'
            // Print each one with a label, using + to join text and variable.
            // Expected output:
            // Name: Ana
            // Age: 21
            // Height: 1.68
            // Student: True
            // Initial: A
            // (Look at how C# prints a bool.)
            // ---------------------------------------------------------------------

            string name = "Ana";
            int age = 21;
            double height = 1.68;
            bool isStudent = true;
            char initial = 'A';

            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Height: {height}");
            Console.WriteLine($"Student: {isStudent}");
            Console.WriteLine($"Initial: {initial}");


            // ---------------------------------------------------------------------
            // Exercise 3 - String interpolation ($"...")
            // Using the SAME variables from Exercise 2, print everything in
            // ONE line with interpolation (no + this time).
            // Expected output:
            // Ana is 21 years old, measures 1.68 m, student: True, initial: A
            // ---------------------------------------------------------------------

            Console.WriteLine($"{name} is {age} years old, measures {height} m, student: {isStudent}, initial: {initial}");


            // ---------------------------------------------------------------------
            // Exercise 4 - Math operators
            // int a = 17;
            // int b = 5;
            // Print the result of: a + b, a - b, a * b, a / b, a % b
            // Expected output:
            // Sum: 22
            // Difference: 12
            // Product: 85
            // Division: 3
            // Remainder: 2
            // Then print 17 divided by 5 so the result is 3.4
            // Expected output:
            // Real division: 3.4
            // (Hint: you saw this same problem in SQL with integer division.)
            // ---------------------------------------------------------------------

            int a = 17;
            int b = 5;

            Console.WriteLine($"Sum: {a + b}");
            Console.WriteLine($"Difference: {a - b}");
            Console.WriteLine($"Product: {a * b}");
            Console.WriteLine($"Division: {a / b}");
            Console.WriteLine($"Remainder: {a % b}");
            Console.WriteLine($"Real division: {(double)a / b}");
            Console.WriteLine($"Sum: {a + b} "  );


            // ---------------------------------------------------------------------
            // Exercise 5 - Changing a variable's value
            // int counter = 0;
            // Then, in this order:
            //   1) add 1 using   counter = counter + 1;
            //   2) add 5 using   the shortcut operator +=
            //   3) add 1 using   the ++ operator
            // Print counter at the end.
            // Expected output:
            // Counter: 7
            // ---------------------------------------------------------------------

            int counter = 0;
            counter = counter + 1;
            counter += 5;
            counter ++;
            Console.WriteLine($"Counter: {counter}");


            // ---------------------------------------------------------------------
            // Exercise 6 - Money with decimal
            // decimal price = 19.99m;
            // int quantity = 3;
            // Calculate the total and print it with exactly 2 decimals.
            // Expected output:
            // Total: 59.97
            // (Hint: inside interpolation you can format a number: {value:F2})
            // ---------------------------------------------------------------------

            decimal price = 19.99m;
            int quantity = 3;
            decimal total = price * quantity;
            Console.WriteLine($"Total: {total:F2}");

        }
    }
}
