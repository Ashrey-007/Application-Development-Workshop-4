using System;
using Task_3;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        // Calling Increase(ref)
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // Calling GetFullName(out)
        string myFullName;
        demo.GetFullName(out myFullName);
        Console.WriteLine("Full Name: " + myFullName);

        // Calling SumAll(params)
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of All Numbers: " + total);
    }
}