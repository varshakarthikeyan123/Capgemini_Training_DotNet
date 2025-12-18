using System;

class EmployeeBonus
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter salary:");
        double salary = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter years of service:");
        int yearsOfService = int.Parse(Console.ReadLine());

        double bonus = 0.0;

        if (yearsOfService > 5)
        {
            bonus = salary * 0.05;
        }

        Console.WriteLine($"Bonus amount is {bonus}");
    }
}
