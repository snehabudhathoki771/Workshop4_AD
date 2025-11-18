using System;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            //Asking user for a day
            Console.Write("Enter a day : ");

            //Read input and trim spaces
            string inputDay = Console.ReadLine()?.Trim() ?? "";

            DayType dayType;

            //checking whether the day is saturday or friday
            if (inputDay.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                inputDay.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine($"It is: {dayType}");

            //Creating first book object
            Book firstBook = new Book("C# Fundamentals", "Sneha Budhathoki", 350.0);

            //Creating second book object by modifying title and price
            Book secondBook = firstBook with { Title = "Advanced C#", Price = 500.0 };

            //Printing first book details
            Console.WriteLine("\nFirst Book Details:");
            Console.WriteLine($"Title: {firstBook.Title}");
            Console.WriteLine($"Author: {firstBook.Author}");
            Console.WriteLine($"Price: {firstBook.Price}");

            Console.ReadLine();
        }
    }
}
