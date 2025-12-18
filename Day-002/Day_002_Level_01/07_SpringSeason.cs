using System;

class SpringSeason
{
    static void Main(string[] args)
    {
        // Input month and day
        int month = int.Parse(args[0]);
        int day = int.Parse(args[1]);

        // Check spring season
        bool isSpring =
            (month == 3 && day >= 20) ||
            (month == 4) ||
            (month == 5) ||
            (month == 6 && day <= 20);

        if (isSpring)
        {
            Console.WriteLine("Its a Spring Season");
        }
        else
        {
            Console.WriteLine("Not a Spring Season");
        }
    }
}
