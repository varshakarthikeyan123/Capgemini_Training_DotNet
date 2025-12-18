using System;

class LargestNumberChecker
{
    static void Main(string[] args)
    {
        // Input numbers
        Console.WriteLine("Enter three numbers:");

        int number1 = int.Parse(Console.ReadLine());
        int number2 = int.Parse(Console.ReadLine());
        int number3 = int.Parse(Console.ReadLine());

        // Boolean checks
        bool isFirstLargest = number1 > number2 && number1 > number3;
        bool isSecondLargest = number2 > number1 && number2 > number3;
        bool isThirdLargest = number3 > number1 && number3 > number2;

        // Display results
        Console.WriteLine($"Is the first number the largest? {isFirstLargest}");
        Console.WriteLine($"Is the second number the largest? {isSecondLargest}");
        Console.WriteLine($"Is the third number the largest? {isThirdLargest}");
    }
}
