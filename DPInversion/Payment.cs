using System;
namespace Payments;

public interface IPayment
{
    double Pay(double Amount);
}
public class Payment:IPayment
{
    
    public double Pay(double Amount)
    {
        return Amount*12;
    }
}