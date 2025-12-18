using System;

class GradeCalculation
{
    static void Main(string[] args)
    {
        // Declare variables for marks
        double physicsMarks;
        double chemistryMarks;
        double mathsMarks;
        double averageMarks;

        // Get Physics marks
        Console.WriteLine("Enter Physics marks:");
        physicsMarks = double.Parse(Console.ReadLine());

        // Get Chemistry marks
        Console.WriteLine("Enter Chemistry marks:");
        chemistryMarks = double.Parse(Console.ReadLine());

        // Get Maths marks
        Console.WriteLine("Enter Maths marks:");
        mathsMarks = double.Parse(Console.ReadLine());

        // Calculate average percentage
        averageMarks = (physicsMarks + chemistryMarks + mathsMarks) / 3;

        // Display average
        Console.WriteLine($"Average Marks: {averageMarks}");

        // Determine grade and remarks
        if (averageMarks >= 80)
        {
            Console.WriteLine("Grade: A");
            Console.WriteLine("Remarks: Level 4, above agency-normalized standards");
        }
        else if (averageMarks >= 70)
        {
            Console.WriteLine("Grade: B");
            Console.WriteLine("Remarks: Level 3, at agency-normalized standards");
        }
        else if (averageMarks >= 60)
        {
            Console.WriteLine("Grade: C");
            Console.WriteLine("Remarks: Level 2, below but approaching agency-normalized standards");
        }
        else if (averageMarks >= 50)
        {
            Console.WriteLine("Grade: D");
            Console.WriteLine("Remarks: Level 1, well below agency-normalized standards");
        }
        else if (averageMarks >= 40)
        {
            Console.WriteLine("Grade: E");
            Console.WriteLine("Remarks: Level 1-, too below agency-normalized standards");
        }
        else
        {
            Console.WriteLine("Grade: R");
            Console.WriteLine("Remarks: Remedial standards");
        }
    }
}
