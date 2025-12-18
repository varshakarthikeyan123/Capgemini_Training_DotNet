using System;

class OddEvenPrinter
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a natural number:");
        int number = int.Parse(Console.ReadLine());

        if (number > 0)
        {
            for (int i = 1; i <= number; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine($"{i} is Even");
                }
                else
                {
                    Console.WriteLine($"{i} is Odd");
                }
            }
        }
        else
        {
            Console.WriteLine("Not a natural number");
        }
    }
}
