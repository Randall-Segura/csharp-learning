using System.IO.Pipes;

namespace Lesson04_ClassesAndObjects
{
    internal class Program
    {
        // =====================================================================
        // OOP - LESSON 1: Classes, objects, constructors and encapsulation
        // Theory: see the chat notes. Rule: ONE class per file (Agregar -> Clase).
        // =====================================================================

        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
            Exercise3();
            Exercise4();
            Exercise5();

            // Extra practice
            Exercise6();
            Exercise7();
            Exercise8();
            Exercise9();
            Exercise10();

            // OOP review
            OopReview1();
            OopReview2();
        }


        static void Exercise1()
        {
            // -----------------------------------------------------------------
            // Exercise 1 - Your first class and objects
            // Create a class Dog in its own file (Dog.cs) with:
            //   - public fields: Name (string) and Breed (string)
            //   - a method Bark() that prints "<Name> the <Breed> says: Woof!"
            // Here, create TWO dogs, set their fields, and call Bark() on each.
            // Expected output:
            // Rex the Labrador says: Woof!
            // Luna the Husky says: Woof!
            // -----------------------------------------------------------------

            Dog dog1 = new Dog();
            dog1.Name = "Sally";
            dog1.Breed = "Doberman";
            dog1.Bark();

            Dog dog2 = new Dog();
            dog2.Name = "Peke";
            dog2.Breed = "Breedless";
            dog2.Bark();

        }


        static void Exercise2()
        {
            // -----------------------------------------------------------------
            // Exercise 2 - Constructor
            // Create a class Book (Book.cs) with:
            //   - public properties: Title, Author (string) and Pages (int)
            //   - a constructor that receives the 3 values and sets them
            //   - a method Describe() that RETURNS (not prints) a string
            // Create 2 books using the constructor and print Describe().
            // Expected output:
            // "Clean Code" by Robert C. Martin, 464 pages
            // "The Pragmatic Programmer" by Andy Hunt, 352 pages
            // Then try:  Book empty = new Book();
            // Copy the error code + message into a comment and delete that line.
            // Why does it fail now? Answer in the comment.
            // -----------------------------------------------------------------

            Book cleanCode = new Book("Clean Code", "Robert C. Martin", 464);
            Console.WriteLine(cleanCode.Describe());

            Book pragmaticProgrammer = new Book("The Pragmatic Programmer", "Andy Hunt", 352);
            Console.WriteLine(pragmaticProgrammer.Describe());

            //Book empty = new Book();
            // Why: Book defines a constructor that requires title, author and pages,
            // so C# no longer creates the default empty constructor. A Book cannot
            // exist without its data. Dog works with new Dog() because it has no
            // constructor, so C# gives it an empty default one.

        }


        static void Exercise3()
        {
            // -----------------------------------------------------------------
            // Exercise 3 - Encapsulation: a bank account
            // Create a class BankAccount (BankAccount.cs) with:
            //   - a property Owner (string), set in the constructor
            //   - a property Balance (decimal) that can be READ from outside
            //     but NOT changed from outside (starts at 0)
            //   - a method Deposit(decimal amount):
            //       if amount <= 0 print "Deposit must be positive."
            //       otherwise add it to the balance
            //   - a method Withdraw(decimal amount):
            //       if amount > Balance print "Insufficient funds."
            //       otherwise subtract it from the balance
            // Here run exactly this sequence:
            //   create the account for "Ana"
            //   Deposit(100)  -> Deposit(-20)  -> Withdraw(30)  -> Withdraw(500)
            //   print the final balance with 2 decimals
            // Expected output:
            // Deposit must be positive.
            // Insufficient funds.
            // Ana's balance: 70,00
            // Then try:  account.Balance = 1000000;
            // Copy the error into a comment and delete that line.
            // Why is this error a GOOD thing? Answer in the comment.
            // -----------------------------------------------------------------


            BankAccount anaAccount = new BankAccount("Ana");
            anaAccount.Deposit(100);
            anaAccount.Deposit(-20);
            anaAccount.Withdraw(30);
            anaAccount.Withdraw(500);
            Console.WriteLine($"{anaAccount.Owner}'s balance: {anaAccount.Balance:F2}");
            // anaAccount.Balance = 1000000;
            // anaAccount.Balance = 1000000;
            // Error CS0272: The property 'BankAccount.Balance' cannot be used in this context
            // because the set accessor is inaccessible.
            // Why it's good: nobody can change the balance without going through the
            // validations in Deposit and Withdraw. The compiler catches it before the
            // program even runs.

        }


        static void Exercise4()
        {
            // -----------------------------------------------------------------
            // Exercise 4 - Property with validation
            // Create a class Product (Product.cs) with:
            //   - an auto-property Name (string)
            //   - a FULL property Price (decimal) with a private field _price.
            //     The setter must reject negative prices:
            //     print "Price cannot be negative." and keep the old price.
            // Here:
            //   create a product, Name = "Mouse", Price = 15
            //   then try Price = -5
            //   print the product
            // Expected output:
            // Price cannot be negative.
            // Mouse: 15,00
            // -----------------------------------------------------------------

            Product mouse = new Product("Mouse");
            mouse.Price = 15;
            mouse.Price = -5;
            Console.WriteLine($"{mouse.Name}: {mouse.Price:F2}");

        }


        static void Exercise5()
        {
            // -----------------------------------------------------------------
            // Exercise 5 - Preview of your Internship Tracker
            // Create a class JobApplication (JobApplication.cs) with:
            //   - properties Company and Position (string), set in the constructor
            //   - a property Status (string): readable from outside, but only the
            //     class can change it. It starts as "Applied".
            //   - a method UpdateStatus(string newStatus) that only accepts:
            //     "Applied", "Interview", "Offer" or "Rejected".
            //     Anything else -> print "Invalid status: <newStatus>"
            //   - a method Summary() that returns "<Company> - <Position> [<Status>]"
            // Here:
            //   create an application for "Philips", "Software Intern"
            //   print Summary()
            //   UpdateStatus("Interview") and print Summary()
            //   UpdateStatus("Hired") and print Summary()
            // Expected output:
            // Philips - Software Intern [Applied]
            // Philips - Software Intern [Interview]
            // Invalid status: Hired
            // Philips - Software Intern [Interview]
            // -----------------------------------------------------------------


            JobApplication philipsApplication = new JobApplication("Philips", "Software Intern");
            Console.WriteLine(philipsApplication.Summary());
            philipsApplication.UpdateStatus("Interview");
            Console.WriteLine(philipsApplication.Summary());
            philipsApplication.UpdateStatus("Hired");
            Console.WriteLine(philipsApplication.Summary());

        }


        // =====================================================================
        // EXTRA PRACTICE - Classes, constructors, properties and methods
        // Remember: one class per file.
        // =====================================================================

        static void Exercise6()
        {
            // -----------------------------------------------------------------
            // Exercise 6 - Methods that calculate (Rectangle)
            // Create a class Rectangle with:
            //   - properties Width and Height (double), set in the constructor
            //     and never changed after that
            //   - a method Area() that returns the area
            //   - a method Perimeter() that returns the perimeter
            //   - a method IsSquare() that returns true if Width equals Height
            // Create a 4 x 5 rectangle and a 3 x 3 rectangle and print:
            // Expected output:
            // 4x5 -> area: 20, perimeter: 18, square: False
            // 3x3 -> area: 9, perimeter: 12, square: True
            // -----------------------------------------------------------------

          Rectangle r1 = new Rectangle(4, 5);
          Rectangle r2 = new Rectangle(3, 3);

          Console.WriteLine($"{r1.Width}x{r1.Height} -> area: {r1.Area()}, perimeter: {r1.Perimeter()}, square: {r1.IsSquare()}");
          Console.WriteLine($"{r2.Width}x{r2.Height} -> area: {r2.Area()}, perimeter: {r2.Perimeter()}, square: {r2.IsSquare()}");
          

        }


        static void Exercise7()
        {
            // -----------------------------------------------------------------
            // Exercise 7 - Encapsulation (Counter)
            // Create a class Counter with:
            //   - a property Value (int): readable from outside, only the class
            //     can change it. Starts at 0.
            //   - Increment() -> adds 1
            //   - Decrement() -> subtracts 1, but Value can never go below 0:
            //     if it is already 0, print "Counter cannot go below 0."
            //   - Reset() -> back to 0
            // Run exactly this sequence:
            //   Increment, Increment, Increment, Decrement, print Value,
            //   Reset, Decrement, print Value
            // Expected output:
            // Value: 2
            // Counter cannot go below 0.
            // Value: 0
            // -----------------------------------------------------------------


            Counter counter1 = new Counter();
            counter1.Increment();
            counter1.Increment();
            counter1.Increment();
            counter1.Decrement();
            Console.WriteLine($"Value: {counter1.Value}");
            counter1.Reset();
            counter1.Decrement();
            Console.WriteLine($"Value: {counter1.Value}");

        }


        static void Exercise8()
        {
            // -----------------------------------------------------------------
            // Exercise 8 - Full property with validation (Student)
            // Create a class Student with:
            //   - a property Name (string), set in the constructor
            //   - a FULL property Grade (int) with a backing field.
            //     Only accepts values from 0 to 100. Otherwise print
            //     "Grade must be between 0 and 100." and keep the old grade.
            //   - a method HasPassed() that returns true if Grade is 70 or more
            // Create a student "Ana", set Grade = 85, then try Grade = 120.
            // Expected output:
            // Grade must be between 0 and 100.
            // Ana: 85 - Passed: True
            // -----------------------------------------------------------------

            Student ana = new Student("Ana");
            ana.Grade = 85;
            ana.Grade = 120;
            Console.WriteLine($"{ana.Name}: {ana.Grade} - Passed: {ana.HasPassed()}");

        }


        static void Exercise9()
        {
            // -----------------------------------------------------------------
            // Exercise 9 - Computed property (Temperature)
            // Create a class Temperature with:
            //   - a property Celsius (double) with get and set
            //   - a READ-ONLY property Fahrenheit that is CALCULATED from
            //     Celsius every time you read it (no backing field, no set).
            //     Formula: Celsius * 9 / 5 + 32
            // Create one temperature with Celsius = 25 and print both values.
            // Then change Celsius to 100 and print both again.
            // Expected output:
            // 25,0 C = 77,0 F
            // 100,0 C = 212,0 F
            // (Notice: you never assign Fahrenheit, it updates by itself.)
            // -----------------------------------------------------------------

            Temperature temperature = new Temperature();
            temperature.Celsius = 25;
            Console.WriteLine($"{temperature.Celsius:F1} C = {temperature.Fahrenheit:F1} F");
            temperature.Celsius = 100;
            Console.WriteLine($"{temperature.Celsius:F1} C = {temperature.Fahrenheit:F1} F");

        }


        static void Exercise10()
        {
            // -----------------------------------------------------------------
            // Exercise 10 - Objects inside objects (ShoppingCart)
            // Create a class ShoppingCart that uses your Product class:
            //   - a private List<Product> to store the products
            //   - a method AddProduct(Product product)
            //   - a property ItemCount (int) that returns how many products
            //     there are (read-only)
            //   - a method Total() that returns the sum of all prices (decimal)
            // Add 3 products: Mouse 15, Keyboard 30, Cable 12,50
            // Expected output:
            // Items: 3
            // Total: 57,50
            // -----------------------------------------------------------------

            ShoppingCart cart = new ShoppingCart();

            Product mouse = new Product("Mouse");
            mouse.Price = 15;
            Product keyboard = new Product("Keyboard");
            keyboard.Price = 30;
            Product cable = new Product("Cable");
            cable.Price = 12.50m;
            cart.AddProduct(mouse);
            cart.AddProduct(keyboard);
            cart.AddProduct(cable);

           

            Console.WriteLine($"Items: {cart.ItemCount}");
            Console.WriteLine($"Total: {cart.Total():F2}");

        }

        // =====================================================================
        // OOP REVIEW - Everything together (no new topics)
        // Theme: a water monitor for the dogs.
        // =====================================================================

        static void OopReview1()
        {
            // -----------------------------------------------------------------
            // OOP Review 1 - WaterBowl
            // Create a class WaterBowl (WaterBowl.cs) with:
            //   - properties Location (string) and CapacityMl (int), set in the
            //     constructor and never changed after that
            //   - a property CurrentMl (int): readable from outside, only the
            //     class can change it. Starts at 0.
            //   - a COMPUTED property LevelPercent (double): how full the bowl
            //     is, from 0 to 100 (careful with integer division!)
            //   - a COMPUTED property NeedsRefill (bool): true if LevelPercent
            //     is less than 25
            //   - a method Fill(int ml):
            //       if ml <= 0 print "Amount must be positive."
            //       if it does not fit, leave the bowl at its full capacity
            //       and print "Bowl is full."
            //       otherwise add it
            //   - a method Drink(int ml):
            //       if ml > CurrentMl print "Not enough water."
            //       otherwise subtract it
            //   - a method Status() that RETURNS the text shown below
            // Here run exactly this sequence:
            //   create the bowl "Kitchen" with capacity 2000
            //   Fill(1500), Drink(300), Fill(-50), print Status()
            //   Drink(5000), Drink(900), print Status()
            //   Fill(9000), print Status()
            // Expected output:
            // Amount must be positive.
            // Kitchen: 1200/2000 ml (60%) - Refill: False
            // Not enough water.
            // Kitchen: 300/2000 ml (15%) - Refill: True
            // Bowl is full.
            // Kitchen: 2000/2000 ml (100%) - Refill: False
            //
            // Bonus: what happens if you call Drink(-500)? Fix it.
            // Does one of your older classes have the same bug?
            // -----------------------------------------------------------------

            WaterBowl Kitchen = new WaterBowl("Kitchen", 2000);
            Kitchen.Fill(1500);
            Kitchen.Drink(300);
            Kitchen.Fill(-50);
            Console.WriteLine(Kitchen.Status());
            Kitchen.Drink(5000);
            Kitchen.Drink(900);
            Console.WriteLine(Kitchen.Status());
            Kitchen.Fill(9000);
            Console.WriteLine(Kitchen.Status());

            


        }


        static void OopReview2()
        {
            // -----------------------------------------------------------------
            // OOP Review 2 - BowlMonitor (objects inside objects + LINQ)
            // Create a class BowlMonitor (BowlMonitor.cs) that uses WaterBowl:
            //   - a private List<WaterBowl> to store the bowls
            //   - a method AddBowl(WaterBowl bowl)
            //   - a read-only property BowlCount (int)
            //   - a method TotalWater() that returns the sum of CurrentMl (int)
            //   - a method BowlsToRefill() that returns a List<WaterBowl> with
            //     only the bowls that need a refill
            // Here create 3 bowls, fill them and add them to the monitor:
            //   Kitchen: capacity 2000, filled with 300
            //   Garden:  capacity 3000, filled with 2400
            //   Garage:  capacity 1000, filled with 200
            // Expected output:
            // Bowls: 3
            // Total water: 2900 ml
            // Bowls to refill: 2
            // - Kitchen (15%)
            // - Garage (20%)
            // -----------------------------------------------------------------

            WaterBowl kitchen = new WaterBowl("Kitchen", 2000);
            kitchen.Fill(300);
            WaterBowl garden = new WaterBowl("Garden", 3000);
            garden.Fill(2400);
            WaterBowl garage = new WaterBowl("Garage", 1000);
            garage.Fill(200);

            BowlMonitor monitor = new BowlMonitor();
            monitor.AddBowl(kitchen);
            monitor.AddBowl(garden);
            monitor.AddBowl(garage);

            Console.WriteLine($"Bowls: {monitor.BowlCount}");
            Console.WriteLine($"Total water: {monitor.TotalWater()} ml");

            List<WaterBowl> bowlsToRefill = monitor.BowlsToRefill();
            Console.WriteLine($"Bowls to refill: {bowlsToRefill.Count}");

            foreach(WaterBowl bowl in bowlsToRefill)
            {
                Console.WriteLine($"- {bowl.Location} ({bowl.LevelPercent:F0}%)");
            }
            
       


        }
    }
}
