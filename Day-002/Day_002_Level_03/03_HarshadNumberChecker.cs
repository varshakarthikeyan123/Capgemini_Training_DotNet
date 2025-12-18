using System;

class HarshadNumberChecker
{
    static void Main(string[] args)
    {
        // Input number
        Console.WriteLine("Enter a number:");
        int number = int.Parse(Console.ReadLine());

        int originalNumber = number;
        int sumOfDigits = 0;

        // Loop to calculate sum of digits
        while (number != 0)
        {
            int digit = number % 10;
            sumOfDigits += digit;
            number = number / 10;
        }

        // Check Harshad condition
        if (originalNumber % sumOfDigits == 0)
        {
            Console.WriteLine("The number is a Harshad Number.");
        }
        else
        {
            Console.WriteLine("The number is not a Harshad Number.");
        }
    }
}
