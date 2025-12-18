using System;

class FactorialFor
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a positive number:");
        int number = int.Parse(Console.ReadLine());

        if (number > 0)
        {
            int factorial = 1;

            for (int i = 1; i <= number; i++)
            {
                factorial *= i;
            }

            Console.WriteLine($"Factorial of {number} is {factorial}");
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }
}
