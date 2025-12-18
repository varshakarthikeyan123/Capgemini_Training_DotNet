using System;

class FriendsComparison
{
    static void Main(string[] args)
    {
        // Input ages
        Console.WriteLine("Enter Amar's age:");
        int amarAge = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter Akbar's age:");
        int akbarAge = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter Anthony's age:");
        int anthonyAge = int.Parse(Console.ReadLine());

        // Input heights
        Console.WriteLine("Enter Amar's height:");
        double amarHeight = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter Akbar's height:");
        double akbarHeight = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter Anthony's height:");
        double anthonyHeight = double.Parse(Console.ReadLine());

        // Find youngest
        if (amarAge <= akbarAge && amarAge <= anthonyAge)
            Console.WriteLine("Amar is the youngest.");
        else if (akbarAge <= anthonyAge)
            Console.WriteLine("Akbar is the youngest.");
        else
            Console.WriteLine("Anthony is the youngest.");

        // Find tallest
        if (amarHeight >= akbarHeight && amarHeight >= anthonyHeight)
            Console.WriteLine("Amar is the tallest.");
        else if (akbarHeight >= anthonyHeight)
            Console.WriteLine("Akbar is the tallest.");
        else
            Console.WriteLine("Anthony is the tallest.");
    }
}
