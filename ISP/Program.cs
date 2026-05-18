using System;
using IWorkers;
using FullTimeEmployees;
using ContractEmployees;

public class Program
{
    static void Main(string[] args)
    {
        //Interface Segregation Principle
        //It states that classes should not be forced to implement the methods or interfaces.

        // IWorker worker = new FullTimeEmployee();
        // worker.MonthlySalary = 1000;
        // worker.OtherBenifits = 2000;
        // Console.WriteLine($"{worker.CalculateNetSalary()}");

        

    }
}