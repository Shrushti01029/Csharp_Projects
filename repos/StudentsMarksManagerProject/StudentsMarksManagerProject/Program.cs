using System;

class StudentMarksManager
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Student Marks Manager Using Arrays ====\n");

        // Ask how many students
        Console.Write("Enter number of students: ");
        int n = Convert.ToInt32(Console.ReadLine());

        // Array to store marks
        int[] marks = new int[n];

        // Input marks
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Enter marks for student {i + 1}: ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\n--- Student Marks ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Student {i + 1}: {marks[i]}");
        }

        // Calculate sum, average, max, min using array
        int sum = 0;
        int max = marks[0];
        int min = marks[0];

        foreach (int m in marks)
        {
            sum += m;
            if (m > max) max = m;
            if (m < min) min = m;
        }

        double average = (double)sum / n;

        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Total Marks = {sum}");
        Console.WriteLine($"Average Marks = {average:F2}");
        Console.WriteLine($"Highest Marks = {max}");
        Console.WriteLine($"Lowest Marks = {min}");

        // Sort the array
        Array.Sort(marks);
        Console.WriteLine("\nMarks in Ascending Order:");
        foreach (int m in marks)
        {
            Console.Write(m + " ");
        }

        Array.Reverse(marks);
        Console.WriteLine("\nMarks in Descending Order:");
        foreach (int m in marks)
        {
            Console.Write(m + " ");
        }

        Console.WriteLine("\n\n==== End of Program ====");
    }
}
