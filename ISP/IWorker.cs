using System;

namespace IWorkers;

public interface IWorker
{
    public string Id{get;set;}
    public string Email{get;set;}
    public string PhoneNumber{get;set;}


}

public interface IFullWorker:IWorker
{
    public double MonthlySalary{get;set;}
    public double OtherBenifits{get;set;}

    public double CalculateNetSalary();
}

public interface IContractWorker : IWorker
{
    public double MonthlySalary{get;set;}
    public double OtherBenifits{get;set;}

    public double CalculateWorkedSalary();
}