namespace Lesson02_StringsAndInput;

class Program
{
    static void Main(string[] args)
    {
        // =====================================================================
        // LESSON 1 - PART 2: var, working with text, reading user input
        // Run from the terminal:  cd Lesson02_StringsAndInput   then   dotnet run
        // (Remember: Ctrl + S before dotnet run)
        // =====================================================================
        //
        // QUICK NOTES (read before starting)
        //
        // 1) var -> the compiler figures out the type from the value
        //        var city = "Alajuela";   // city is a string
        //        var year = 2026;         // year is an int
        //    The type is decided ONCE and can never change.
        //    var needs a value on the same line:  var x;  -> error
        //
        // 2) Text (string) has members you call with a dot:
        //        text.Length          -> number of characters   (PROPERTY: no parentheses)
        //        text.ToUpper()       -> "HELLO"                 (METHOD: parentheses)
        //        text.ToLower()       -> "hello"
        //        text.Trim()          -> removes spaces at the start and end
        //        text.Contains("x")   -> true / false
        //        text.Replace("a", "b")
        //    These methods do NOT change the original text, they RETURN a new one.
        //
        // 3) Special characters inside "..." (escape sequences):
        //        \n  -> new line        \t  -> tab
        //        \"  -> a double quote  \\  -> a backslash
        //
        // 4) Reading from the keyboard:
        //        string? answer = Console.ReadLine();   // ALWAYS returns text
        //    The ? means "it could be empty (null)". Use string? for now.
        //    To turn text into a number:
        //        int n = int.Parse("42");
        //        decimal d = decimal.Parse("2,50");
        //
        // 5) YOUR PC uses comma as the decimal separator (Spanish settings),
        //    so numbers print like 1,68 and you must TYPE decimals with a comma.
        //    That is normal, not a bug.
        // =====================================================================


        // ---------------------------------------------------------------------
        // Exercise 1 - var
        // Declare city = "Alajuela" and year = 2026 using var. Print them.
        // Then, on a new line, try to assign "hello" to year.
        // Copy the compiler error into a comment and delete that line.
        // Expected output:
        // Alajuela - 2026
        // ---------------------------------------------------------------------

        var city = "Alajuela";
        var year = 2026;
        Console.WriteLine($"{city} - {year}");
        // year = "hello";  -> Error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int'


        // ---------------------------------------------------------------------
        // Exercise 2 - String members
        // string course = "  Object Oriented Programming  ";
        // First save course.Trim() in a new variable called clean.
        // Then print, each on its own line:
        //   1) clean
        //   2) clean in UPPERCASE
        //   3) the length of clean
        //   4) whether clean contains "Oriented"
        //   5) clean with "Programming" replaced by "Design"
        //   6) the original course again, between brackets [ ]
        // Expected output:
        // Object Oriented Programming
        // OBJECT ORIENTED PROGRAMMING
        // 27
        // True
        // Object Oriented Design
        // [  Object Oriented Programming  ]
        // (Line 6 proves that the methods did not change the original.)
        // ---------------------------------------------------------------------

        string course = "  Object Oriented Programming  ";
        string clean = course.Trim();
        Console.WriteLine(clean);
        Console.WriteLine(clean.ToUpper());
        Console.WriteLine(clean.Length);
        Console.WriteLine(clean.Contains("Oriented"));
        Console.WriteLine(clean.Replace("Programming", "Design"));
        Console.WriteLine($"[{course}]");



        // ---------------------------------------------------------------------
        // Exercise 3 - Escape sequences
        // Using ONE single Console.WriteLine, print these 3 lines:
        // Expected output:
        // She said "Hi"	and left.
        // Path: C:\Users\Ana
        // Done!
        // (There is a TAB between "Hi" and "and".)
        // ---------------------------------------------------------------------

        Console.WriteLine("She said \"Hi\"\tand left.\nPath: C:\\Users\\Ana\nDone!");


        // ---------------------------------------------------------------------
        // Exercise 4 - Comparing text
        // string a = "CSharp";
        // string b = "csharp";
        // Print whether a and b are equal using ==.
        // Then print whether they are equal ignoring upper/lower case.
        // Expected output:
        // Same text: False
        // Same ignoring case: True
        // (Hint: you already know a method from Exercise 2 that helps.)
        // ---------------------------------------------------------------------

        string a = "CSharp";
        string b = "csharp";

        Console.WriteLine($"Same text: {a == b}");
        Console.WriteLine($"Same ignoring case: {a.ToLower() == b.ToLower()}");


        // ---------------------------------------------------------------------
        // Exercise 5 - Reading input
        // Ask the user for their name and their birth year.
        // Convert the year to int and calculate their age in 2026.
        // Example run (the user types what comes after the colon):
        // Name: Ana
        // Birth year: 2004
        // Hi Ana, you turn 22 in 2026.
        // (Hint: use Console.Write for the question so the answer
        //  is typed on the same line.)
        // ---------------------------------------------------------------------

        //Console.Write("Name: ");
        //string? name = Console.ReadLine();
        //Console.Write("Birth year: ");
        //string? birthYearText = Console.ReadLine();

        //int birthYear = int.Parse(birthYearText);

        //int age = 2026 - birthYear;
        //Console.WriteLine($"Hi {name}, you turn {age} in 2026.");



        // ---------------------------------------------------------------------
        // Exercise 6 - Mini receipt (puts everything together)
        // Ask for a product name, its price (decimal) and a quantity (int).
        // Print a receipt. The product name must be in UPPERCASE and all money
        // with 2 decimals.
        // Example run:
        // Product: coffee
        // Price: 2,5
        // Quantity: 4
        // --- RECEIPT ---
        // COFFEE x4
        // Unit price: 2,50
        // Total: 10,00
        // ---------------------------------------------------------------------

        Console.Write("Product: ");
        string? productName = Console.ReadLine();
        Console.Write("Price: ");
        string? priceText = Console.ReadLine();
        Console.Write("Quantity: ");
        string? quantityText = Console.ReadLine();

        decimal price = decimal.Parse(priceText);
        int quantity = int.Parse(quantityText);
        decimal total = price * quantity;

        Console.WriteLine("--- RECEIPT ---");
        Console.WriteLine($"{productName.ToUpper()} x{quantity}");
        Console.WriteLine($"Unit price: {price:F2}");
        Console.WriteLine($"Total: {total:F2}");


    }
}
