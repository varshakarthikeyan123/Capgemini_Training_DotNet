using System;

class ArmstrongNumberChecker
{
	static void Main(string[] args)
	{
		// Get input number
		Console.WriteLine("Enter a number:");
		int number = int.Parse(Console.ReadLine());

		// Store original number
		int originalNumber = number;

		// Variable to store sum of cubes
		int sumOfCubes = 0;

		// Loop until number becomes zero
		while (number != 0)
		{
			// Get last digit
			int digit = number % 10;

			// Add cube of digit to sum
			sumOfCubes += digit * digit * digit;

			// Remove last digit
			number = number / 10;
		}

		// Check Armstrong condition
		if (sumOfCubes == originalNumber)
		{
			Console.WriteLine("The number is an Armstrong Number.");
		}
		else
		{
			Console.WriteLine("The number is not an Armstrong Number.");
		}
	}
}
