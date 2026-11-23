using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment = new Assignment("Sterling Shaw", "Programming with Classes");

        MathAssignment mathAssignment = new MathAssignment("Sterling Shaw", "Fractions", "7.3", "8-19");

        WritingAssignment writingAssignment = new WritingAssignment("Sterling Shaw", "European History", "The Causes of World War II");

        Console.Clear();

        Console.WriteLine("Assignment:");
        Console.WriteLine(assignment.GetSummary());
        Console.WriteLine();

        Console.WriteLine("Math Assignment:");
        Console.WriteLine(mathAssignment.GetSummary());
        Console.WriteLine(mathAssignment.GetHomeworkList());
        Console.WriteLine();

        Console.WriteLine("Writing Assignment:");
        Console.WriteLine(writingAssignment.GetSummary());
        Console.WriteLine(writingAssignment.GetWritingInformation());
    }
}