using System;

class VariablesAndDataTypes
{
    static void Main(string[] args)
    {
        // Integer type
        int age = 25;

        // Double type (decimal values)
        double salary = 55000.75;

        // Float type
        float temperature = 36.6f;

        // Character type
        char grade = 'A';

        // String type
        string name = "Shrushti jadhav";

        // Boolean type
        bool isEmployed = true;

        // DateTime type
        DateTime currentDate = DateTime.Now;

        // Constants
        const double PI = 3.14159;

        // Implicitly typed variable (var keyword)
        var city = "India";

        // Display all variables
        Console.WriteLine("---- Variable & Data Types Example ----");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Salary: " + salary);
        Console.WriteLine("Temperature: " + temperature);
        Console.WriteLine("Grade: " + grade);
        Console.WriteLine("Employed: " + isEmployed);
        Console.WriteLine("Current Date & Time: " + currentDate);
        Console.WriteLine("Constant PI: " + PI);
        Console.WriteLine("City: " + city);

        // Example of type conversion
        string ageString = age.ToString();
        int convertedAge = Convert.ToInt32("30");

        Console.WriteLine("\nConverted Values:");
        Console.WriteLine("Age as String: " + ageString);
        Console.WriteLine("Converted Age from String: " + convertedAge);

        // Example of arithmetic operation
        int sum = age + convertedAge;
        Console.WriteLine("\nSum of Ages: " + sum);
    }
}