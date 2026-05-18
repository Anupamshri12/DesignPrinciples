using System;
using Payments;
using Orders;
public class Program
{
    static void Main(string[] args)
    {
        //High-level classes are related/dependent upon low-level classes if no 
        //interface or abstraction is there which causes tight coupling.
        //Dependency inversion solves this issue as it promotes the loose coupling by 
        //not making high-level classes to dependent upon the low-level and no tight coupling 
        //with any functions.
        Order neworder = new Order(new Payment());
        neworder.ConfirmOrder(1000);
    }
}