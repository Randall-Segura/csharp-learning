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

        }
    }
}
