using System;

class DivisibleByFive
{
    static void Main(string[] args)
    {
        // Prompt user for input
        Console.WriteLine("Enter a number:");

        // Read input
        int number = int.Parse(Console.ReadLine());

        // Check divisibility
        bool isDivisibleByFive = number % 5 == 0;

        // Display result
        Console.WriteLine($"Is the number {number} divisible by 5? {isDivisibleByFive}");
    }
}
