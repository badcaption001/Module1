
using System;
using System.Collections.Generic;


abstract class PaymentProcessor
{
    protected decimal Money { get; set; }

  
    public PaymentProcessor(decimal amount)
    {
        Money = amount;
    }

    
    public abstract void ProcessPayment();

  
    public void PrintReceipt()
    {
        Console.WriteLine($"Payment Receipt: Amount = ₹{Money}");
    }
}
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Authorization Successful!");
        Console.WriteLine($"Processing Credit Card payment of ₹{Amount}");
    }
}

class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal Login Verification Successful!");
        Console.WriteLine($"Processing PayPal payment of ₹{Amount}");
    }
}

class Program
{
    static void Main()
    {
        // Dynamic polymorphism
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        payments.Add(new CreditCardProcessor(500));
        payments.Add(new PayPalProcessor(1000));

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();

            Console.WriteLine("-------------------------");
        }
    }
}
