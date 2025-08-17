using System;

class Greeter
{
    // Greet by name
    public void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    // Greet by name and time of day
    public void Greet(string name, string timeOfDay)
    {
        Console.WriteLine($"Good {timeOfDay}, {name}!");
    }

    // Greet with no parameters
    public void Greet()
    {
        Console.WriteLine("Hello! Welcome!");
    }

    // Greet multiple people
    public void Greet(string[] names)
    {
        Console.WriteLine("Hello, everyone: " + string.Join(", ", names));
    }
}

class GreetingSystemDemo
{
    static void Main(string[] args)
    {
        Greeter greeter = new Greeter();

        Console.WriteLine("==== Greeting System Using Method Overloading ====\n");

        // Different greetings
        greeter.Greet();  // No parameter
        greeter.Greet("shrushti");  // Name only
        greeter.Greet("Jadhav", "morning");  // Name + time of day
        greeter.Greet(new string[] { "Alice", "Bob", "Charlie" });  // Array of names

        Console.WriteLine("\n==== End of Program ====");
    }
}