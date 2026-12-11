namespace Lesson05_CollectionsAndLinq
{
    internal class Program
    {
        // =====================================================================
        // LESSON 2: Collections (List, Dictionary, HashSet) and LINQ
        // Theory: see the chat notes. Comment out the calls you don't need.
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


        // =====================================================================
        // PART A - COLLECTIONS
        // =====================================================================

        static void Exercise1()
        {
            // -----------------------------------------------------------------
            // Exercise 1 - List<string>
            // Create a List<string> called courses with "C#", "SQL" and "Python".
            // Then: add "Git", remove "Python".
            // Print the count, then every course with foreach, then whether
            // the list contains "SQL".
            // Expected output:
            // Count: 3
            // - C#
            // - SQL
            // - Git
            // Has SQL: True
            // -----------------------------------------------------------------

            List<String> courses = new List<string> { "C#", "SQL", "Python" };
            courses.Add("Git");
            courses.Remove("Python");
            Console.WriteLine("Count: " + courses.Count);

            foreach (string course in courses)
            {
                Console.WriteLine($"- {course}");
            }

            Console.WriteLine("Has SQL: " + courses.Contains("SQL"));


        }


        static void Exercise2()
        {
            // -----------------------------------------------------------------
            // Exercise 2 - Looping a List<int> (no LINQ yet!)
            // List<int> scores with: 85, 92, 78, 95, 60
            // Using ONE foreach, calculate the sum and the highest score.
            // Then calculate the average (careful with integer division).
            // Expected output:
            // Sum: 410
            // Max: 95
            // Average: 82,00
            // -----------------------------------------------------------------

            List<int> scores = new List<int> {85, 92, 78, 95, 60};
            int sum = 0;
            int highestScore = scores[1];
            

            foreach(int s in scores)
            {
                sum+=s;

                if (s > highestScore)
                {
                    highestScore = s;
                }


            }

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Max: {highestScore}");
            Console.WriteLine($"Average: {((sum / (double)scores.Count)):F2}");

        }


        static void Exercise3()
        {
            // -----------------------------------------------------------------
            // Exercise 3 - Dictionary<string, int>: word counter
            // string sentence = "the cat and the dog and the bird";
            // Split it into words (hint: sentence.Split(' ') returns a string[])
            // and count how many times each word appears using a Dictionary.
            // Print every word with its count, then the count of "the" only.
            // Expected output:
            // the: 3
            // cat: 1
            // and: 2
            // dog: 1
            // bird: 1
            // "the" appears 3 times
            // (Same idea as LeetCode 242, now in C#.)
            // -----------------------------------------------------------------

            string sentence = "the cat and the dog and the bird";
            string [] words = sentence.Split(' ');
            Dictionary<string, int> wordCounter = new Dictionary<string, int>();

            foreach(string word in words)
            {
                if (wordCounter.ContainsKey(word)){
                    wordCounter[word]+=1;
                }
                else
                {
                    wordCounter[word] = 1;
                }
            }

            foreach(var item in wordCounter)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }

            Console.WriteLine($"\"the\" appears {wordCounter["the"]} times");




        }


        static void Exercise4()
        {
            // -----------------------------------------------------------------
            // Exercise 4 - HashSet<int>: LeetCode 217 in C#
            // Write a method (below this one):
            //   ContainsDuplicate -> receives an int[] and returns a bool
            // It must use a HashSet<int> and stop as soon as it finds a duplicate.
            // Call it with { 1, 2, 3, 1 } and { 1, 2, 3, 4 }.
            // Expected output:
            // [1, 2, 3, 1] -> True
            // [1, 2, 3, 4] -> False
            // (Hint for printing the array: string.Join(", ", nums))
            // -----------------------------------------------------------------

            int[] numbers1 = {1,2,3,1};
            int[] numbers2 = [1,2,3,4];

            Console.WriteLine(ContainsDuplicate(numbers1));
            Console.WriteLine($"[1,2,3,4] -> {ContainsDuplicate(numbers2)}");

        }

        static bool ContainsDuplicate(int[] numbers)
        {

            HashSet<int> seen = new HashSet<int>();

            foreach(int number in numbers)
            {
                if (seen.Contains(number))
                {
                    return true;
                }
                else
                {

                    seen.Add(number);
                }

                
                
            }
            return false;
            
        }


        // =====================================================================
        // PART B - LINQ
        // All these exercises use the list returned by GetApplications()
        // (at the end of this file). It's the same data as your SQL practice.
        //     List<Application> apps = GetApplications();
        // =====================================================================

        static void Exercise5()
        {
            // -----------------------------------------------------------------
            // Exercise 5 - Where (filter)
            // Get the rejected applications and print "<Company> - <Position>".
            // (Same as SQL exercise 1.)
            // Expected output:
            // Amazon - SDE Intern
            // IBM - Programmer IBMi Intern
            // Workday - Data Engineer Intern
            // -----------------------------------------------------------------

        }


        static void Exercise6()
        {
            // -----------------------------------------------------------------
            // Exercise 6 - OrderByDescending + Take
            // Print the 3 applications with the most interviews:
            // "<Company> - <Position> (<InterviewCount>)"
            // Expected output:
            // Workday - Data Engineer Intern (2)
            // Workday - Software Engineer Intern (2)
            // IBM - Data Intern (2)
            // -----------------------------------------------------------------

        }


        static void Exercise7()
        {
            // -----------------------------------------------------------------
            // Exercise 7 - Count, Any, Sum
            // Print:
            //   how many applications have status "Applied"
            //   whether ANY application has status "Offer"
            //   the total number of interviews across all applications
            // Expected output:
            // Applied: 3
            // Any offer: True
            // Total interviews: 9
            // -----------------------------------------------------------------

        }


        static void Exercise8()
        {
            // -----------------------------------------------------------------
            // Exercise 8 - GroupBy (like SQL GROUP BY + COUNT)
            // Count applications per status, from most to least.
            // (Same as SQL exercise 2.)
            // Expected output:
            // Applied: 3
            // Rejected: 3
            // Interview: 2
            // Offer: 1
            // -----------------------------------------------------------------

        }


        static void Exercise9()
        {
            // -----------------------------------------------------------------
            // Exercise 9 - GroupBy + Where on groups (like SQL HAVING)
            // Show the cities with more than 2 applications and their count.
            // (Same as SQL exercise 4.)
            // Expected output:
            // Heredia: 4
            // San Jose: 4
            // -----------------------------------------------------------------

        }


        // =====================================================================
        // DATA (don't change)
        // =====================================================================

        static List<Application> GetApplications()
        {
            return new List<Application>
            {
                new Application("Philips", "Alajuela", "Software Intern", "Applied", 0),
                new Application("Intel", "Heredia", "GPU Software Student Worker", "Applied", 0),
                new Application("Intel", "Heredia", "AI Software Intern", "Applied", 0),
                new Application("Amazon", "San Jose", "SDE Intern", "Rejected", 0),
                new Application("IBM", "Heredia", "Programmer IBMi Intern", "Rejected", 1),
                new Application("Workday", "San Jose", "Data Engineer Intern", "Rejected", 2),
                new Application("Workday", "San Jose", "Software Engineer Intern", "Interview", 2),
                new Application("IBM", "Heredia", "Data Intern", "Offer", 2),
                new Application("Amazon", "San Jose", "Support Engineer Intern", "Interview", 2),
            };
        }
    }
}
