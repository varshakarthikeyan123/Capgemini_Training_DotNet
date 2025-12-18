using System;

class SumUntilNegative
{
    static void Main(string[] args)
    {
        double total = 0.0;

        Console.WriteLine("Enter numbers (negative or zero to stop):");

        while (true)
        {
            double inputValue = double.Parse(Console.ReadLine());

            if (inputValue <= 0)
            {
                break;
            }

            total += inputValue;
        }

        Console.WriteLine($"Total sum is {total}");
    }
}
