namespace Task_3;

public class ParameterDemo
{
    // Increasing using ref
    public void Increase(ref int number)
    {
        number += 10;
    }

    // Getting Full Name using out
    public void GetFullName(out string fullname)
    {
        fullname = "Ashrey Koirala";   // assigning full name 
    }

    // 3. Summing All using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}
