namespace Lesson03_ControlFlowAndMethods
{
    internal class Program
    {
        // =====================================================================
        // LESSON 1 - PART 3: Decisions (if, switch), loops and methods
        // Theory: see the chat notes. Each exercise is a method; comment out
        // the calls in Main that you don't want to run (Ctrl + K, Ctrl + C).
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

            int score = 85;

            if (score >= 90)
            {
                Console.WriteLine($"Score {score}: A");
            }
            else if (score >= 80)
            {
                Console.WriteLine($"Score {score}: B");
            }
            else if (score >= 70)
            {
                Console.WriteLine($"Score {score}: C");
            }
            else
            {
                Console.WriteLine($"Score {score}: F");
            }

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

            int age = 20;
            bool hasTicket = false;
            bool isVip = true;

            bool canEnter = age >= 18 && (hasTicket || isVip);

            Console.WriteLine($"Can enter: {canEnter}");

            bool hasToBuyTicket = !hasTicket && !isVip;

            Console.WriteLine($"Must buy ticket: {hasToBuyTicket}");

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

            int day = 3;

            switch (day)
            {
                case 1:
                    Console.WriteLine($"Day {day}: Monday");
                    break;
                case 2:
                    Console.WriteLine($"Day {day}: Tuesday");
                    break;
                case 3:
                    Console.WriteLine($"Day {day}: Wednesday");
                    break;
                case 4:
                    Console.WriteLine($"Day {day}: Thursday");
                    break;
                case 5:
                    Console.WriteLine($"Day {day}: Friday");
                    break;
                case 6:
                    Console.WriteLine($"Day {day}: Saturday");
                    break;
                case 7:
                    Console.WriteLine($"Day {day}: Sunday");
                    break;
                default:
                    Console.WriteLine("Invalid day");
                    break;

            }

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

            //Console.Write("Number: ");
            //string? textNumber = Console.ReadLine();

            //if (int.TryParse(textNumber, out int intNumber))
            //{
            //    Console.WriteLine($"Double: {intNumber * 2}");
            //}
            //else
            //{
            //    Console.WriteLine($"\"{textNumber}\" is not a valid number.");
            //}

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


            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"7 x {i} = {7 * i}");
            }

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



            //int counter = 0;
            //int sum = 0;

            //while (true)
            //{
            //    Console.Write("Number (0 to stop): ");
            //    string? input = Console.ReadLine();
            //    int number = int.Parse(input);
            //    if (number == 0)
            //    {
            //        break;
            //    }

            //    counter++;
            //    sum += number;

            //}

            //Console.WriteLine($"You entered {counter} numbers. Sum: {sum}");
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

            for (int i = 1; i <= 15; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }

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

            Console.WriteLine($"Add(4, 6) = {Add(4,6)}");
            Console.WriteLine($"IsEven(7) = {IsEven(7)}");
            Console.WriteLine($"IsEven(10) = {IsEven(10)}");
            Console.WriteLine(Greet("Ana"));

        }

        static int Add(int a, int b)
        {
            return a + b;
        }

        static bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        static string Greet(string name)
        {
            return $"Hi, {name}!";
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

            // Bonus: A method is better because the grading logic lives in one place (DRY).
            // If the rules change (e.g. A starts at 93), I change one line instead of four,
            // and all calls stay consistent. It's also easier to read and to test.

            Console.WriteLine($"95 -> {GetGrade(95)}");
            Console.WriteLine($"85 -> {GetGrade(85)}");
            Console.WriteLine($"72 -> {GetGrade(72)}");
            Console.WriteLine($"40 -> {GetGrade(40)}");

        }

        static string GetGrade(int grade)
        {
            if (grade >= 90)
            {
                return "A";
            }
            else if (grade >= 80)
            {
                return "B";
            }
            else if (grade >= 70)
            {
                return "C";
            }
            else
            {
                return "F";
            }
        }
    }
}
