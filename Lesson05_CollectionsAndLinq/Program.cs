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
            // Exercise1();
            // Exercise2();
            // Exercise3();
            // Exercise4();
            Exercise5();
            Exercise6();
            Exercise7();
            Exercise8();
            Exercise9();

            // Review of Part A (do them without looking at Exercises 1-4)
            //Review1();
            //Review2();
            //Review3();
            //Review4();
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

            List<int> scores = new List<int> { 85, 92, 78, 95, 60 };
            int sum = 0;
            int highestScore = scores[1];


            foreach (int s in scores)
            {
                sum += s;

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
            string[] words = sentence.Split(' ');
            Dictionary<string, int> wordCounter = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (wordCounter.ContainsKey(word))
                {
                    wordCounter[word] += 1;
                }
                else
                {
                    wordCounter[word] = 1;
                }
            }

            foreach (var item in wordCounter)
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

            int[] numbers1 = { 1, 2, 3, 1 };
            int[] numbers2 = [1, 2, 3, 4];

            Console.WriteLine(ContainsDuplicate(numbers1));
            Console.WriteLine($"[1,2,3,4] -> {ContainsDuplicate(numbers2)}");

        }

        static bool ContainsDuplicate(int[] numbers)
        {

            HashSet<int> seen = new HashSet<int>();

            foreach (int number in numbers)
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
        // REVIEW - PART A (collections)
        // Same ideas as Exercises 1-4, different data. Try them WITHOUT looking
        // at your old solutions. Only check them if you are stuck.
        // =====================================================================

        static void Review1()
        {
            // -----------------------------------------------------------------
            // Review 1 - List<string>
            // Create a List<string> called tools with "Git", "Docker", "Linux".
            // Then: insert "VS Code" at the BEGINNING of the list (hint: Insert),
            // and remove "Docker".
            // Print the count, then every tool NUMBERED starting at 1
            // (hint: a for loop with the index), then the index of "Linux".
            // Expected output:
            // Count: 3
            // 1. VS Code
            // 2. Git
            // 3. Linux
            // Linux is at index 2
            // -----------------------------------------------------------------

            List<string> tools = new List<string> { "Git", "Docker", "Linux" };

            tools.Insert(0, "VS Code");
            tools.Remove("Docker");

            Console.WriteLine($"Count: {tools.Count}");

            for (int i = 0; i < tools.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tools[i]}");
            }

            Console.WriteLine($"Linux is at index {tools.IndexOf("Linux")}");

        }


        static void Review2()
        {
            // -----------------------------------------------------------------
            // Review 2 - Looping a List<double> (no LINQ)
            // List<double> temperatures with: 23.5, 19.0, 27.8, 21.2, 25.5
            // Using ONE foreach, calculate: the sum, the LOWEST temperature,
            // and how many days were above 22. Then the average.
            // Expected output:
            // Sum: 117,00
            // Min: 19,00
            // Average: 23,40
            // Days above 22: 3
            // -----------------------------------------------------------------

            List<double> temperatures = new List<double> { 23.5, 19.0, 27.8, 21.2, 25.5 };

            double tempSum = 0;
            double tempMin = temperatures[0];
            int above22 = 0;

            foreach (double temperature in temperatures)
            {
                tempSum += temperature;

                if (temperature < tempMin)
                {
                    tempMin = temperature;
                }

                if (temperature > 22)
                {
                    above22++;
                }
            }

            Console.WriteLine($"Sum: {tempSum:F2}");
            Console.WriteLine($"Min: {tempMin:F2}");
            Console.WriteLine($"Average: {tempSum / temperatures.Count:F2}");
            Console.WriteLine($"Days above 22: {above22}");



        }


        static void Review3()
        {
            // -----------------------------------------------------------------
            // Review 3 - Dictionary<char, int>: letter counter
            // string word = "banana";
            // Count how many times each LETTER appears (hint: you can foreach
            // over a string, each element is a char).
            // Print every letter with its count, then the most frequent letter.
            // Expected output:
            // b: 1
            // a: 3
            // n: 2
            // Most frequent: a (3)
            // -----------------------------------------------------------------

            Dictionary<char, int> letterCounter = new Dictionary<char, int>();
            string word = "banana";

            foreach (char letter in word)
            {
                if (letterCounter.ContainsKey(letter))
                {
                    letterCounter[letter]++;

                }
                else
                {
                    letterCounter[letter] = 1;
                }

            }

            foreach (var item in letterCounter)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }

            char mostRepeated = ' ';
            int freqCounter = 0;

            foreach (var item in letterCounter)
            {
                if (item.Value > freqCounter)
                {
                    mostRepeated = item.Key;
                    freqCounter = item.Value;
                }

            }

            Console.WriteLine($"Most frequent: {mostRepeated} ({freqCounter})");


        }


        static void Review4()
        {
            // -----------------------------------------------------------------
            // Review 4 - HashSet<string>
            // string[] names = { "Ana", "Luis", "Ana", "Sofi", "Luis", "Ana" };
            // a) Print how many DIFFERENT names there are.
            //    (hint: a HashSet can be created directly from an array:
            //     new HashSet<string>(names))
            // b) Write a method GetDuplicates(string[] names) that returns a
            //    List<string> with the names that appear more than once, each
            //    one only ONCE, in the order they were first repeated.
            //    Use a HashSet to remember the names you have already seen.
            // Expected output:
            // Unique names: 3
            // Duplicates: Ana, Luis
            // -----------------------------------------------------------------


            string[] names = { "Ana", "Luis", "Ana", "Sofi", "Luis", "Ana" };
            HashSet<string> uniqueNames = new HashSet<string>(names);
            Console.WriteLine($"Unique names: {uniqueNames.Count}");
            Console.WriteLine($"Duplicates: {string.Join(", ", GetDuplicates(names))}");


        }

        static List<string> GetDuplicates(string[] names)
        {

            HashSet<string> seen = new HashSet<string>();
            List<string> duplicateNames = new List<string>();
            foreach (string name in names)
            {
                if (seen.Contains(name))
                {
                    if (!duplicateNames.Contains(name))
                    {
                        duplicateNames.Add(name);

                    }


                }
                else
                {
                    seen.Add(name);

                }

            }

            return duplicateNames;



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

            List<Application> applications = GetApplications();

            var rejected = applications.Where(a => a.Status == "Rejected");

            foreach (var app in rejected)
            {
                Console.WriteLine($"{app.Company} - {app.Position}");
            }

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

            List<Application> applications = GetApplications();

            var moreApplications = applications
                .OrderByDescending(a => a.InterviewCount)
                .Take(3);

            foreach( var app in moreApplications)
            {
                Console.WriteLine($"{app.Company} - {app.Position} ({app.InterviewCount})");
            }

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


            List<Application> applications = GetApplications();

            int appliedCount = applications.Count(a => a.Status == "Applied");
            bool hasOffer = applications.Any(a => a.Status == "Offer");
            int totalInterviews = applications.Sum(a => a.InterviewCount);



            Console.WriteLine($"Applied: {appliedCount}");
            Console.WriteLine($"Any offer: {hasOffer}");
            Console.WriteLine($"Total interviews: {totalInterviews}");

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

            List<Application> applications = GetApplications();

            var byStatus = applications
                .GroupBy(a => a.Status)
                .OrderByDescending(g => g.Count());
            

            foreach (var group in byStatus)
            {
                Console.WriteLine($"{group.Key}: {group.Count()}");
            }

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

            List<Application> applications = GetApplications();

            var citiesWithMoreThanTwo = applications
                .GroupBy(a => a.City)
                .Where(g => g.Count() > 2);

            foreach (var group in citiesWithMoreThanTwo)
            {
                Console.WriteLine($"{group.Key}: {group.Count()}");
            }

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
