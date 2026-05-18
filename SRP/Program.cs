using System;
using Invoices;
public class Program
{
    public static void Main(string [] args)
    {
        //Why SRP ?
        //It states this is single responsibilty principle means it states a class should
        //have single reason to change.
        //Like if all things that calculate invoice logic and database save is in same class
        //then if i want to change calculation logic and database then it becomes hectic and
        //complex and many reason to change. so to make it more modular we use SRP.
        Invoice newinvoice = new Invoice(1000.00);
        InvoiceRepository repo = new InvoiceRepository();
        InvoicePrinter newprinter = new InvoicePrinter();

        repo.Save(newinvoice);
        newprinter.PrintInvoice(newinvoice);
    }
}