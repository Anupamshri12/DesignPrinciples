using System;
using IPayments;
using Payments;
public class Program
{
    public static void Main(string[] args)
    {
        //OCP is open-closed principle which states that 
        //A class is open for extension and closed for modification.
        //Like payment we can add multiple classes/new methods without affecting the existing code.
        //either use if/else which is example of modification and is not recommended.
        IPayment newpayment = new Cash();
        newpayment.Pay(1000);
    }
}