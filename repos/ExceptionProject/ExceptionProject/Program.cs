using System;

class SafeDivisionCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Safe Division Calculator (Exception Handling) ====\n");

        try
        {
            // Input numerator
            Console.Write("Enter Numerator: ");
            int numerator = Convert.ToInt32(Console.ReadLine());

            // Input denominator
            Console.Write("Enter Denominator: ");
            int denominator = Convert.ToInt32(Console.ReadLine());

            // Perform division
            int result = numerator / denominator;

            Console.WriteLine($"\nResult: {numerator} / {denominator} = {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("\n❌ Error: Division by zero is not allowed.");
            Console.WriteLine($"System Message: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("\n❌ Error: Invalid input! Please enter only numbers.");
            Console.WriteLine($"System Message: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n❌ An unexpected error occurred.");
            Console.WriteLine($"System Message: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nProgram execution finished (finally block executed).");
        }

        Console.WriteLine("\n==== End of Program ====");
    }
}
