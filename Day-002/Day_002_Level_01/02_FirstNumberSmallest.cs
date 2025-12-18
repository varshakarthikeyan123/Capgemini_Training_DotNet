using System;

class LargestOfThreeNumbers
{
    static void Main(string[] args)
    {
        int num1, num2, num3;

        Console.Write("Enter first number: ");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        num2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter third number: ");
        num3 = Convert.ToInt32(Console.ReadLine());

        // Checking largest number
        if (num1 > num2 && num1 > num3)
        {
            Console.WriteLine("First number is the largest.");
        }
        else if (num2 > num3)
        {
            Console.WriteLine("Second number is the largest.");
        }
        else
        {
            Console.WriteLine("Third number is the largest.");
        }
    }
}
