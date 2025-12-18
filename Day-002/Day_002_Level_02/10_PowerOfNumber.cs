using System;

class PowerOfNumber
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter base number:");
        int number = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter power:");
        int power = int.Parse(Console.ReadLine());

        int result = 1;

        for (int i = 1; i <= power; i++)
        {
            result *= number;
        }

        Console.WriteLine($"Result: {result}");
    }
}
