using System;
using IPayments;

namespace Payments;
public class UPI : IPayment
{
    public void Pay(double Amount)
    {
        Console.WriteLine($"Paid amount {Amount} using UPI");
    }
}
public class DebitCard : IPayment
{
    public void Pay(double Amount)
    {
        Console.WriteLine($"Paid amount {Amount} using Debit Card");
    }
}
public class Cash : IPayment
{
    public void Pay(double Amount)
    {
        Console.WriteLine($"Paid amount {Amount} using Cash");
    }
}