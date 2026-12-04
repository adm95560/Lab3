using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3AdamA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Lab 3 - Book Class Demo =====");
            Console.WriteLine();

            // 1) Create objects (instantiate the Book class)

            // Object created with the parameterized constructor
            Book book1 = new Book("The Little Prince", "Antoine de Saint-Exupery", 96, 12.99, 1943);

            // Another object with the parameterized constructor
            Book book2 = new Book("Clean Code", "Robert C. Martin", 464, 45.50, 2008);

            // Object created with the default constructor, then filled with the setters
            Book book3 = new Book();
            book3.Title = "C# Programming Basics";
            book3.Author = "Jane Smith";
            book3.Pages = 350;
            book3.Price = 39.99;
            book3.Year = 2024;

            // 2) Call the methods
            Console.WriteLine("--- All books ---");
            book1.DisplayInfo();
            book2.DisplayInfo();
            book3.DisplayInfo();

            // Using the getters
            Console.WriteLine("Getter test: book2 was written by " + book2.Author + ".");
            Console.WriteLine();

            // Borrow and return
            Console.WriteLine("--- Borrow / Return ---");
            book1.Borrow();
            book1.Borrow();      // already borrowed -> error message
            book1.ReturnBook();
            book1.ReturnBook();  // not borrowed -> message
            Console.WriteLine();

            // Discount
            Console.WriteLine("--- Discount ---");
            Console.WriteLine("Price of \"" + book2.Title + "\" before: $" + book2.Price.ToString("0.00"));
            double newPrice = book2.ApplyDiscount(20);
            Console.WriteLine("Price after 20% discount: $" + newPrice.ToString("0.00"));
            Console.WriteLine();

            // Days to read
            Console.WriteLine("--- Reading time ---");
            Console.WriteLine("Reading 100 pages a day, \"" + book3.Title + "\" takes "
                + book3.DaysToRead(100) + " days.");
            Console.WriteLine();

            // Setter validation: invalid values are corrected by the setters
            Console.WriteLine("--- Setter validation ---");
            book3.Pages = -50;
            book3.Price = -10;
            book3.Title = "";
            Console.WriteLine("After invalid values (-50 pages, -10 price, empty title):");
            book3.DisplayInfo();

            Console.WriteLine("Press any key to exit...");
            // Console.ReadKey(); // uncomment to keep the window open
        }
    }
}
