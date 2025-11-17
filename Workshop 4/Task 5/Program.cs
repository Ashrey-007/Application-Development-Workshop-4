using System;
public enum DayType
{
    Weekday,
    Weekend
}

public record Book(string title, string author, double price);


class Program
{
    static void Main(string[] args)
    {
        // ENUM

        Console.Write("Enter a day (Example: Sunday): ");
        string inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine("It is: " + dayType);
        Console.WriteLine();


        // RECORD 

        // Creating first object
        Book book1 = new Book("C# Basics", "Ashrey Koirala", 499.99);

        // Creating second object using 'with' expression
        Book book2 = book1 with { title = "Advanced C#", price = 799.99 };

        // Printing first object
        Console.WriteLine("Book 1:");
        Console.WriteLine($"Title: {book1.title}, Author: {book1.author}, Price: {book1.price}");
        Console.WriteLine();

        // Deconstructing second object
        var (title, author, price) = book2;

        Console.WriteLine("Book 2 (Deconstructed):");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");
    }
}