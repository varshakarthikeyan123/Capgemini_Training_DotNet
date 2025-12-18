using System;

class LeapYearChecker
{
    static void Main(string[] args)
    {
        // Prompt user for input
        Console.WriteLine("Enter a year:");
        int year = int.Parse(Console.ReadLine());

        // Check Gregorian calendar validity
        if (year >= 1582)
        {
            if (year % 400 == 0)
            {
                Console.WriteLine("The year is a Leap Year.");
            }
            else if (year % 100 == 0)
            {
                Console.WriteLine("The year is not a Leap Year.");
            }
            else if (year % 4 == 0)
            {
                Console.WriteLine("The year is a Leap Year.");
            }
            else
            {
                Console.WriteLine("The year is not a Leap Year.");
            }
        }
        else
        {
            Console.WriteLine("Year must be greater than or equal to 1582.");
        }
    }
}
