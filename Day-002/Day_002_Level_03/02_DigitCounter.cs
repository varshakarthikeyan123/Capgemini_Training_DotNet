using System;

class DigitCounter
{
    static void Main(string[] args)
    {
        // Input number
        Console.WriteLine("Enter a number:");
        int number = int.Parse(Console.ReadLine());

        // Variable to count digits
        int count = 0;

        // Loop until number becomes zero
        while (number != 0)
        {
            // Remove last digit
            number = number / 10;

            // Increase count
            count++;
        }

        // Display digit count
        Console.WriteLine($"Number of digits: {count}");
    }
}
