using System;

class SwitchCalculator
{
    static void Main(string[] args)
    {
        // Input first number
        Console.WriteLine("Enter first number:");
        double first = double.Parse(Console.ReadLine());

        // Input second number
        Console.WriteLine("Enter second number:");
        double second = double.Parse(Console.ReadLine());

        // Input operator
        Console.WriteLine("Enter operator (+, -, *, /):");
        string op = Console.ReadLine();

        double result;

        // Perform calculation using switch
        switch (op)
        {
            case "+":
                result = first + second;
                Console.WriteLine($"Result: {result}");
                break;

            case "-":
                result = first - second;
                Console.WriteLine($"Result: {result}");
                break;

            case "*":
                result = first * second;
                Console.WriteLine($"Result: {result}");
                break;

            case "/":
                if (second != 0)
                {
                    result = first / second;
                    Console.WriteLine($"Result: {result}");
                }
                else
                {
                    Console.WriteLine("Division by zero is not allowed.");
                }
                break;

            default:
                Console.WriteLine("Invalid Operator.");
                break;
        }
    }
}
