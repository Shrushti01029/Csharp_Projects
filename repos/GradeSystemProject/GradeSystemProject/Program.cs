using System;

class GradingSystem
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Student Grading System Using Conditionals ====\n");

        // Input student details
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Marks (0 - 100): ");
        int marks = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n--- Result ---");
        Console.WriteLine($"Student: {name}");
        Console.WriteLine($"Marks: {marks}");

        // Conditional statements
        if (marks >= 90 && marks <= 100)
        {
            Console.WriteLine("Grade: A+ (Excellent)");
        }
        else if (marks >= 80)
        {
            Console.WriteLine("Grade: A (Very Good)");
        }
        else if (marks >= 70)
        {
            Console.WriteLine("Grade: B (Good)");
        }
        else if (marks >= 60)
        {
            Console.WriteLine("Grade: C (Average)");
        }
        else if (marks >= 50)
        {
            Console.WriteLine("Grade: D (Pass)");
        }
        else if (marks >= 0)
        {
            Console.WriteLine("Grade: F (Fail)");
        }
        else
        {
            Console.WriteLine("Invalid Marks! Please enter between 0 - 100.");
        }

        // Bonus: Ternary Operator
        string status = (marks >= 50) ? "✅ Passed" : "❌ Failed";
        Console.WriteLine($"Status: {status}");

        Console.WriteLine("\n==== End of Program ====");
    }
}
