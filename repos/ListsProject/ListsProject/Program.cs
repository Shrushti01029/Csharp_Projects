using System;
using System.Collections.Generic;

class BrowserHistory
{
    static void Main(string[] args)
    {
        Stack<string> history = new Stack<string>();
        int choice;

        do
        {
            Console.WriteLine("\n--- Browser History Simulator ---");
            Console.WriteLine("1. Visit a new page");
            Console.WriteLine("2. Go back");
            Console.WriteLine("3. View history");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter page URL: ");
                    string page = Console.ReadLine();
                    history.Push(page);
                    Console.WriteLine("Page visited!");
                    break;
                case 2:
                    if (history.Count > 0)
                    {
                        Console.WriteLine("Going back from: " + history.Pop());
                    }
                    else
                    {
                        Console.WriteLine("No pages in history.");
                    }
                    break;
                case 3:
                    Console.WriteLine("Browser History:");
                    foreach (var p in history)
                    {
                        Console.WriteLine(p);
                    }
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