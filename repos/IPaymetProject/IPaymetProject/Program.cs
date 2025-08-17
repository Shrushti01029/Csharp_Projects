using System;

// Define interface
interface IPayment
{
    void MakePayment(double amount);
}

// Implementing interface in CreditCard class
class CreditCard : IPayment
{
    public void MakePayment(double amount)
    {
        Console.WriteLine($"Payment of ${amount} done using Credit Card.");
    }
}

// Implementing interface in PayPal class
class PayPal : IPayment
{
    public void MakePayment(double amount)
    {
        Console.WriteLine($"Payment of ${amount} done using PayPal.");
    }
}

// Implementing interface in BankTransfer class
class BankTransfer : IPayment
{
    public void MakePayment(double amount)
    {
        Console.WriteLine($"Payment of ${amount} done using Bank Transfer.");
    }
}

class PaymentSystem
{
    static void Main(string[] args)
    {
        Console.WriteLine("==== Payment System Using Interface ====\n");

        Console.Write("Enter payment amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nChoose Payment Method:");
        Console.WriteLine("1. Credit Card");
        Console.WriteLine("2. PayPal");
        Console.WriteLine("3. Bank Transfer");
        Console.Write("Enter choice (1-3): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        IPayment payment;

        switch (choice)
        {
            case 1:
                payment = new CreditCard();
                break;
            case 2:
                payment = new PayPal();
                break;
            case 3:
                payment = new BankTransfer();
                break;
            default:
                Console.WriteLine("Invalid choice!");
                return;
        }

        payment.MakePayment(amount);

        Console.WriteLine("\n==== End of Program ====");
    }
}
