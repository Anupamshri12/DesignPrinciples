using System;
namespace IPayments;

interface IPayment
{
    void Pay(double Amount);
}