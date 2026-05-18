using System;
using Payments;
namespace Orders;

public class Order
{
    public readonly IPayment payment;
    public Order(IPayment _payment)
    {
        payment = _payment;
    }

    public void ConfirmOrder(double Amount)
    {
        Console.WriteLine($"Paid rupees {payment.Pay(Amount)}");

    }
}