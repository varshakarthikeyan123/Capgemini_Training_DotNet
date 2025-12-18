using System;

class NumberTypeChecker
{
    static void Main(string[] args)
    {
        // Input number
        Console.WriteLine("Enter a number:");
        int number = int.Parse(Console.ReadLine());

        // Condition checks
        if (number > 0)
        {
            Console.WriteLine("Positive");
        }
        else if (number < 0)
        {
            Console.WriteLine("Negative");
        }
        else
        {
            Console.WriteLine("Zero");
        }
    }
}
