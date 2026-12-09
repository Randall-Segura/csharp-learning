namespace Lesson03_ControlFlowAndMethods
{
    internal class Program
    {
        // =====================================================================
        // LESSON 1 - PART 3: Decisions (if, switch), loops and methods
        // Run from the terminal:  cd Lesson03_ControlFlowAndMethods   then   dotnet run
        // =====================================================================
        //
        // HOW THIS FILE WORKS
        // Each exercise lives in its own METHOD (a named block of code), e.g.
        //     static void Exercise1() { ... }
        // Main calls them by name:  Exercise1();
        // To run only some exercises, comment out the calls you don't need
        // inside Main (Ctrl + K, Ctrl + C). No more commenting whole blocks!
        // You will learn to write your own methods in Exercises 8 and 9.
        //
        // QUICK NOTES
        //
        // 1) Comparison operators (result is bool):
        //        ==  equal       !=  not equal
        //        >   greater     >=  greater or equal
        //        <   less        <=  less or equal
        //
        // 2) Logical operators (combine bools):
        //        &&  AND -> true only if BOTH are true
        //        ||  OR  -> true if AT LEAST ONE is true
        //        !   NOT -> flips true/false
        //
        // 3) if / else if / else:
        //        if (temperature > 30)
        //        {
        //            Console.WriteLine("Hot");
        //        }
        //        else if (temperature > 20)
        //        {
        //            Console.WriteLine("Nice");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Cold");
        //        }
        //    Only the FIRST true condition runs. Order matters.
        //
        // 4) switch -> pick one option from many exact values:
        //        switch (option)
        //        {
        //            case 1:
        //                Console.WriteLine("One");
        //                break;
        //            default:
        //                Console.WriteLine("Other");
        //                break;
        //        }
        //    Every case MUST end with break.
        //
        // 5) Loops:
        //        for (int i = 1; i <= 5; i++)   -> repeat a KNOWN number of times
        //        {
        //            Console.WriteLine(i);
        //        }
        //
        //        while (condition)              -> repeat WHILE something is true
        //        {
        //            ...                        (make sure it eventually becomes false!)
        //        }
        //
        // 6) Safe conversion with TryParse (no crash with "abc"):
        //        if (int.TryParse(text, out int number))
        //        {
        //            // it worked: use number
        //        }
        //        else
        //        {
        //            // it was not a valid number
        //        }
        //    TryParse returns true/false and puts the result in "number".
        //
        // 7) Methods:
        //        static int Square(int n)       -> returns an int, receives an int
        //        {
        //            return n * n;
        //        }
        //        static void SayHi()            -> void = returns nothing
        //        {
        //            Console.WriteLine("Hi");
        //        }
        //    Use it:  int result = Square(4);   // 16
        //    Method names use PascalCase: Square, SayHi, GetGrade.
        // =====================================================================

        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
            Exercise3();
            Exercise4();
            Exercise5();
            Exercise6();
            Exercise7();
            Exercise8();
            Exercise9();
        }


        static void Exercise1()
        {
            // -----------------------------------------------------------------
            // Exercise 1 - if / else if / else
            // int score = 85;
            // Print the letter grade:
            //   90 or more -> A
            //   80 or more -> B
            //   70 or more -> C
            //   less than 70 -> F
            // Expected output:
            // Score 85: B
            // Then change score to 95, 72 and 40 to test every branch
            // (A, C and F). Leave it at 85 when you finish.
            // -----------------------------------------------------------------

        }


        static void Exercise2()
        {
            // -----------------------------------------------------------------
            // Exercise 2 - Logical operators
            // int age = 20;
            // bool hasTicket = false;
            // bool isVip = true;
            // A person can enter a concert if they are 18 or older AND
            // (they have a ticket OR they are VIP).
            // Save the result in a bool called canEnter and print it.
            // Then print whether the person must buy a ticket
            // (they must buy one if they do NOT have a ticket AND are NOT VIP).
            // Expected output:
            // Can enter: True
            // Must buy ticket: False
            // -----------------------------------------------------------------

        }


        static void Exercise3()
        {
            // -----------------------------------------------------------------
            // Exercise 3 - switch
            // int day = 3;
            // Print the day name using switch:
            //   1 Monday, 2 Tuesday, 3 Wednesday, 4 Thursday,
            //   5 Friday, 6 Saturday, 7 Sunday, anything else: Invalid day
            // Expected output:
            // Day 3: Wednesday
            // Test with day = 9 too (Invalid day), then leave it at 3.
            // -----------------------------------------------------------------

        }


        static void Exercise4()
        {
            // -----------------------------------------------------------------
            // Exercise 4 - TryParse (no more crashes, no more null warnings)
            // Ask the user for a whole number.
            // If it is valid, print its double. If not, print an error.
            // Example run 1:
            // Number: 21
            // Double: 42
            // Example run 2:
            // Number: abc
            // "abc" is not a valid number.
            // -----------------------------------------------------------------

        }


        static void Exercise5()
        {
            // -----------------------------------------------------------------
            // Exercise 5 - for loop
            // Print the multiplication table of 7, from 1 to 10.
            // Expected output:
            // 7 x 1 = 7
            // 7 x 2 = 14
            // ...
            // 7 x 10 = 70
            // -----------------------------------------------------------------

        }


        static void Exercise6()
        {
            // -----------------------------------------------------------------
            // Exercise 6 - while loop
            // Keep asking the user for numbers until they type 0.
            // Then print how many numbers they entered (without the 0)
            // and their sum.
            // Example run:
            // Number (0 to stop): 5
            // Number (0 to stop): 10
            // Number (0 to stop): 3
            // Number (0 to stop): 0
            // You entered 3 numbers. Sum: 18
            // (You can assume the user always types valid numbers.)
            // -----------------------------------------------------------------

        }


        static void Exercise7()
        {
            // -----------------------------------------------------------------
            // Exercise 7 - FizzBuzz (a classic interview question!)
            // Print the numbers from 1 to 15, but:
            //   multiples of 3 -> print Fizz instead of the number
            //   multiples of 5 -> print Buzz instead of the number
            //   multiples of BOTH 3 and 5 -> print FizzBuzz
            // Expected output:
            // 1
            // 2
            // Fizz
            // 4
            // Buzz
            // Fizz
            // 7
            // 8
            // Fizz
            // Buzz
            // 11
            // Fizz
            // 13
            // 14
            // FizzBuzz
            // (Hint: remember % from Part 1. And remember: order matters in if.)
            // -----------------------------------------------------------------

        }


        static void Exercise8()
        {
            // -----------------------------------------------------------------
            // Exercise 8 - Writing your own methods
            // Write these 3 methods BELOW this one (outside Exercise8, but
            // inside class Program), then call them from here:
            //   Add      -> receives two ints, returns their sum
            //   IsEven   -> receives an int, returns true if it is even
            //   Greet    -> receives a name, returns the text "Hi, <name>!"
            // Expected output:
            // Add(4, 6) = 10
            // IsEven(7) = False
            // IsEven(10) = True
            // Hi, Ana!
            // (The methods only RETURN values. Printing happens here.)
            // -----------------------------------------------------------------

        }


        static void Exercise9()
        {
            // -----------------------------------------------------------------
            // Exercise 9 - Reusing logic with a method
            // Move the grading logic from Exercise 1 into a new method:
            //   GetGrade -> receives a score (int), returns the letter (string)
            // Then call it here for 95, 85, 72 and 40.
            // Expected output:
            // 95 -> A
            // 85 -> B
            // 72 -> C
            // 40 -> F
            // (Bonus question: why is a method better than copying the
            //  if/else code 4 times? Answer in a comment.)
            // -----------------------------------------------------------------

        }
    }
}
