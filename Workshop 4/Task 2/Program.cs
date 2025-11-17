using System;
using Task_2;

class Program
{
    static void Main(string[] args)
    {
        // Creating object of Calculator
        Calculator calc = new Calculator();

        // Calling PrintWelcome()
        calc.PrintWelcome();

        // Calling Add()
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        // Calling Multiply()
        int product1 = calc.Multiply(5, 3); // both parameters
        int product2 = calc.Multiply(7);    // uses default value 1

        Console.WriteLine("Multiplication (5 * 3): " + product1);
        Console.WriteLine("Multiplication (7 * default 1): " + product2);
    }
}