using System;
using System.Collections.Generic;

class TaskManager
{
    static void Main(string[] args)
    {
        List<string> tasks = new List<string>();
        int choice;

        do
        {
            Console.WriteLine("\n--- Task Manager ---");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. Remove task");
            Console.WriteLine("3. View tasks");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter task: ");
                    tasks.Add(Console.ReadLine());
                    Console.WriteLine("Task added!");
                    break;
                case 2:
                    Console.Write("Enter task to remove: ");
                    string task = Console.ReadLine();
                    if (tasks.Remove(task))
                        Console.WriteLine("Task removed!");
                    else
                        Console.WriteLine("Task not found.");
                    break;
                case 3:
                    Console.WriteLine("All Tasks:");
                    foreach (var t in tasks)
                        Console.WriteLine(t);
                    break;
                case 4:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        } while (choice != 4);
    }
}