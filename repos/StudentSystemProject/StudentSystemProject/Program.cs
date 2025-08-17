using System;
using System.IO;

class StudentRecordSystem
{
    static string filePath = "students.txt";

    static void Main(string[] args)
    {
        Console.WriteLine("==== Student Record Management System ====\n");

        int choice;
        do
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Add Student Record");
            Console.WriteLine("2. View All Records");
            Console.WriteLine("3. Search Record by Name");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudentRecord();
                    break;
                case 2:
                    ViewAllRecords();
                    break;
                case 3:
                    SearchRecord();
                    break;
                case 4:
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }

            Console.WriteLine();

        } while (choice != 4);
    }

    static void AddStudentRecord()
    {
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Student Age: ");
        string age = Console.ReadLine();

        Console.Write("Enter Student Grade: ");
        string grade = Console.ReadLine();

        string record = $"Name: {name}, Age: {age}, Grade: {grade}";

        // Append record to file
        File.AppendAllText(filePath, record + Environment.NewLine);
        Console.WriteLine(" Record added successfully!");
    }

    static void ViewAllRecords()
    {
        if (File.Exists(filePath))
        {
            string[] records = File.ReadAllLines(filePath);
            if (records.Length == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            Console.WriteLine("--- All Student Records ---");
            foreach (string record in records)
            {
                Console.WriteLine(record);
            }
        }
        else
        {
            Console.WriteLine("No records found.");
        }
    }

    static void SearchRecord()
    {
        Console.Write("Enter Student Name to Search: ");
        string searchName = Console.ReadLine().ToLower();

        if (File.Exists(filePath))
        {
            string[] records = File.ReadAllLines(filePath);
            bool found = false;

            foreach (string record in records)
            {
                if (record.ToLower().Contains(searchName))
                {
                    Console.WriteLine("✅ Record Found: " + record);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("❌ Record not found.");
            }
        }
        else
        {
            Console.WriteLine("No records found.");
        }
    }
}
