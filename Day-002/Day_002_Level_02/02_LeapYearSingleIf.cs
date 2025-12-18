using System;

class LeapYearSingleIf
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a year:");
        int year = int.Parse(Console.ReadLine());

        if (year >= 1582 && ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0))
        {
            Console.WriteLine("The year is a Leap Year.");
        }
        else
        {
            Console.WriteLine("The year is not a Leap Year.");
        }
    }
}
