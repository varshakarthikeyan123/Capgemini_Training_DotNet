using System;

class RocketCountdownWhile
{
    static void Main(string[] args)
    {
        // Input countdown value
        Console.WriteLine("Enter countdown start value:");
        int counter = int.Parse(Console.ReadLine());

        // Countdown loop
        while (counter >= 1)
        {
            Console.WriteLine(counter);
            counter--;
        }
    }
}
