using System;

class SumComparisonFor
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a natural number:");
        int number = int.Parse(Console.ReadLine());

        if (number > 0)
        {
            int loopSum = 0;

            for (int i = 1; i <= number; i++)
            {
                loopSum += i;
            }

            int formulaSum = number * (number + 1) / 2;

            Console.WriteLine($"Sum using for loop: {loopSum}");
            Console.WriteLine($"Sum using formula: {formulaSum}");
        }
        else
        {
            Console.WriteLine("Not a natural number");
        }
    }
}
