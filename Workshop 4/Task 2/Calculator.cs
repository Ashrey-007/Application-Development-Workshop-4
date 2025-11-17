namespace Task_2;

public class Calculator
{
    // Print Welcome
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // Add
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Multiply with optional parameter
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}
