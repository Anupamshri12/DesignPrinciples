using System;
using IWorkers;

namespace ContractEmployees;

public class ContractEmployee: IContractWorker
{
     public string Id{get;set;}
    public string Email{get;set;}
    public string PhoneNumber{get;set;}

    public double MonthlySalary{get;set;}
    public double OtherBenifits{get;set;}

    public double CalculateWorkedSalary()=>MonthlySalary+OtherBenifits;
}