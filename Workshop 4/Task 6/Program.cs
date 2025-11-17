using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        int marks, total;

        if (!int.TryParse(marksInput, out marks) || !int.TryParse(totalInput, out total))
        {
            Console.WriteLine("Invalid input! Please enter integers only.");
            return;
        }

        // BREAKPOINT 1

        double percentage = (double)marks / total * 100;

        // BREAKPOINT 2

        Console.WriteLine("Percentage = " + percentage);
    }
}