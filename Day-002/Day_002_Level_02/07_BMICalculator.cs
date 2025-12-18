using System;

class BMICalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter weight in kg:");
        double weight = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter height in cm:");
        double heightInCm = double.Parse(Console.ReadLine());

        // Convert height to meters
        double heightInMeters = heightInCm / 100;

        // Calculate BMI
        double bmi = weight / (heightInMeters * heightInMeters);

        Console.WriteLine($"BMI Value: {bmi}");

        // Determine status
        if (bmi < 18.5)
        {
            Console.WriteLine("Underweight");
        }
        else if (bmi < 25)
        {
            Console.WriteLine("Normal weight");
        }
        else if (bmi < 30)
        {
            Console.WriteLine("Overweight");
        }
        else
        {
            Console.WriteLine("Obese");
        }
    }
}
