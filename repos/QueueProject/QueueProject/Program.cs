using System;
using System.Collections.Generic;

class TicketQueue
{
    static void Main(string[] args)
    {
        Queue<string> ticketQueue = new Queue<string>();
        int choice;

        do
        {
            Console.WriteLine("\n--- Ticket Booking Queue ---");
            Console.WriteLine("1. Add customer to queue");
            Console.WriteLine("2. Serve customer");
            Console.WriteLine("3. View queue");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter customer name: ");
                    ticketQueue.Enqueue(Console.ReadLine());
                    Console.WriteLine("Customer added to queue!");
                    break;
                case 2:
                    if (ticketQueue.Count > 0)
                        Console.WriteLine("Serving: " + ticketQueue.Dequeue());
                    else
                        Console.WriteLine("No customers in queue.");
                    break;
                case 3:
                    Console.WriteLine("Current Queue:");
                    foreach (var customer in ticketQueue)
                        Console.WriteLine(customer);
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
