using System;

// Base class
class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Employee(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

// Derived class for FullTimeEmployee
class FullTimeEmployee : Employee
{
    public double Salary { get; set; }

    public FullTimeEmployee(string name, int age, double salary) : base(name, age)
    {
        Salary = salary;
    }

    public void DisplaySalary()
    {
        Console.WriteLine($"Full-Time Employee Salary: ${Salary}");
    }
}

// Derived class for PartTimeEmployee
class PartTimeEmployee : Employee
{
    public double HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public PartTimeEmployee(string name, int age, double hourlyRate, int hoursWorked) : base(name, age)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public void DisplaySalary()
    {
        Console.WriteLine($"Part-Time Employee Salary: ${HourlyRate * HoursWorked}");
    }
}

class EmployeeManagement
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Employee Management System Using Inheritance ====\n");

        FullTimeEmployee fte = new FullTimeEmployee("Alice", 30, 5000);
        PartTimeEmployee pte = new PartTimeEmployee("Bob", 22, 20, 80);

        Console.WriteLine("Full-Time Employee Info:");
        fte.DisplayInfo();
        fte.DisplaySalary();

        Console.WriteLine("\nPart-Time Employee Info:");
        pte.DisplayInfo();
        pte.DisplaySalary();

        Console.WriteLine("\n==== End of Program ====");
    }
}
