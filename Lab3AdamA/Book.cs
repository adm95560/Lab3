using System;

namespace Lab3AdamA
{
    /// <summary>
    /// The Book class represents a book in a small library.
    /// It shows: private fields, properties with getters/setters,
    /// constructors, and methods.
    /// </summary>
    public class Book
    {
        // ===== Private fields (the data is hidden = encapsulation) =====
        private string _title = "";
        private string _author = "";
        private int _pages;
        private double _price;
        private bool _isBorrowed;

        // ===== Properties (full property syntax: getter + setter) =====

        // Title cannot be empty
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _title = "Unknown Title";
                }
                else
                {
                    _title = value;
                }
            }
        }

        // Author cannot be empty
        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _author = "Unknown Author";
                }
                else
                {
                    _author = value;
                }
            }
        }

        // Pages must be greater than zero
        public int Pages
        {
            get { return _pages; }
            set
            {
                if (value > 0)
                {
                    _pages = value;
                }
                else
                {
                    _pages = 1;
                }
            }
        }

        // Price cannot be negative
        public double Price
        {
            get { return _price; }
            set
            {
                if (value >= 0)
                {
                    _price = value;
                }
                else
                {
                    _price = 0;
                }
            }
        }

        // Read-only property: only a getter, it is changed by the methods Borrow() and ReturnBook()
        public bool IsBorrowed
        {
            get { return _isBorrowed; }
        }

        // Auto-implemented property (short syntax): the compiler creates the hidden field for us
        public int Year { get; set; }

        // ===== Constructors =====

        // Default constructor (no parameters)
        public Book()
        {
            Title = "Unknown Title";
            Author = "Unknown Author";
            Pages = 1;
            Price = 0;
            Year = 2000;
            _isBorrowed = false;
        }

        // Parameterized constructor
        public Book(string title, string author, int pages, double price, int year)
        {
            // We use the properties (not the fields) so the validation in the setters runs
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            Year = year;
            _isBorrowed = false;
        }

        // ===== Methods =====

        // Method 1: display all the information about the book
        public void DisplayInfo()
        {
            Console.WriteLine("Title   : " + Title);
            Console.WriteLine("Author  : " + Author);
            Console.WriteLine("Year    : " + Year);
            Console.WriteLine("Pages   : " + Pages);
            Console.WriteLine("Price   : $" + Price.ToString("0.00"));
            Console.WriteLine("Status  : " + (IsBorrowed ? "Borrowed" : "Available"));
            Console.WriteLine("-----------------------------------");
        }

        // Method 2: borrow the book (returns true if it worked)
        public bool Borrow()
        {
            if (_isBorrowed)
            {
                Console.WriteLine("Sorry, \"" + Title + "\" is already borrowed.");
                return false;
            }

            _isBorrowed = true;
            Console.WriteLine("You borrowed \"" + Title + "\".");
            return true;
        }

        // Method 3: return the book
        public void ReturnBook()
        {
            if (_isBorrowed)
            {
                _isBorrowed = false;
                Console.WriteLine("Thank you for returning \"" + Title + "\".");
            }
            else
            {
                Console.WriteLine("\"" + Title + "\" was not borrowed.");
            }
        }

        // Method 4: apply a discount (percentage) to the price and return the new price
        public double ApplyDiscount(double percent)
        {
            if (percent > 0 && percent <= 100)
            {
                Price = Price - (Price * percent / 100);
            }
            return Price;
        }

        // Method 5: estimate how many days it takes to read the book
        public int DaysToRead(int pagesPerDay)
        {
            if (pagesPerDay <= 0)
            {
                return 0;
            }
            // Round up: 350 pages at 100 pages/day = 4 days
            return (int)Math.Ceiling((double)Pages / pagesPerDay);
        }
    }
}
