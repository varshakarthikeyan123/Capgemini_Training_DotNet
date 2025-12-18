using System;

class DayOfWeekCalculator
{
    static void Main(string[] args)
    {
        // Read command-line arguments
        int month = int.Parse(args[0]);
        int day = int.Parse(args[1]);
        int year = int.Parse(args[2]);

        // Apply given formulas
        int y0 = year - (14 - month) / 12;
        int x = y0 + y0 / 4 - y0 / 100 + y0 / 400;
        int m0 = month + 12 * ((14 - month) / 12) - 2;
        int d0 = (day + x + (31 * m0) / 12) % 7;

        // Display result
        Console.WriteLine($"Day of the week: {d0}");
    }
}
