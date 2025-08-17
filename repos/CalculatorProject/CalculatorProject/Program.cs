using System;

class Calculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Simple Calculator Using Operators ====\n");

        // Input first number
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        // Input second number
        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // Display operator choices
        Console.WriteLine("\nChoose an operator: ");
        Console.WriteLine("1. Addition (+)");
        Console.WriteLine("2. Subtraction (-)");
        Console.WriteLine("3. Multiplication (*)");
        Console.WriteLine("4. Division (/)");
        Console.WriteLine("5. Modulus (%)");
        Console.WriteLine("6. Increment (++) [applied on first number]");
        Console.WriteLine("7. Decrement (--) [applied on first number]");

        Console.Write("\nEnter your choice (1-7): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n--- Result ---");

        switch (choice)
        {
            case 1:
                Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
                break;
            case 2:
                Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
                break;
            case 3:
                Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
                break;
            case 4:
                if (num2 != 0)
                    Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                else
                    Console.WriteLine("Error: Division by zero is not allowed.");
                break;
            case 5:
                Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
                break;
            case 6:
                num1++;
                Console.WriteLine($"Incremented value of first number = {num1}");
                break;
            case 7:
                num1--;
                Console.WriteLine($"Decremented value of first number = {num1}");
                break;
            default:
                Console.WriteLine("Invalid choice. Please select between 1-7.");
                break;
        }

        Console.WriteLine("\n==== End of Program ====");
    }
}
