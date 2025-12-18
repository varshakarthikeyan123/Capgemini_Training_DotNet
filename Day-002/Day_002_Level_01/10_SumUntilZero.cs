using System;

class SumUntilZero
{
    static void Main(string[] args)
    {
        double total = 0.0;
        double inputValue;

        Console.WriteLine("Enter numbers (0 to stop):");

        while (true)
        {
            inputValue = double.Parse(Console.ReadLine());

            if (inputValue == 0)
            {
                break;
            }

            total += inputValue;
        }

        Console.WriteLine($"Total sum is {total}");
    }
}