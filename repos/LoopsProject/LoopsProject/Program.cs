using System;

class LoopProject
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Number Pattern Generator & Analyzer ====\n");

        // Input limit
        Console.Write("Enter a number (limit): ");
        int n = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n--- Using For Loop: Multiplication Table ---");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }

        Console.WriteLine("\n--- Using While Loop: Sum of 1 to N ---");
        int sum = 0, j = 1;
        while (j <= n)
        {
            sum += j;
            j++;
        }
        Console.WriteLine($"Sum of numbers from 1 to {n} = {sum}");

        Console.WriteLine("\n--- Using Do-While Loop: Countdown ---");
        int k = n;
        do
        {
            Console.Write(k + " ");
            k--;
        } while (k >= 1);

        Console.WriteLine("\n\n--- Pattern Printing (Using Nested Loops) ---");
        for (int row = 1; row <= n; row++)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\n==== End of Program ====");
    }
}
