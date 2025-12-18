using System;

class AbundantNumberChecker
{
    static void Main(string[] args)
    {
        // Input number
        Console.WriteLine("Enter a number:");
        int number = int.Parse(Console.ReadLine());

        int sumOfDivisors = 0;

        // Find divisors excluding the number itself
        for (int i = 1; i < number; i++)
        {
            if (number % i == 0)
            {
                sumOfDivisors += i;
            }
        }

        // Check Abundant condition
        if (sumOfDivisors > number)
        {
            Console.WriteLine("The number is an Abundant Number.");
        }
        else
        {
            Console.WriteLine("The number is not an Abundant Number.");
        }
    }
}
