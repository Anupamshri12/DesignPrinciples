using System;

namespace Invoices;
public class Invoice
{
    public double Amount{get;set;}
    public Invoice(double Amount)
    {
        this.Amount = Amount;
    }
    public double CalculateInvoice()
    {
        return 12*Amount;
    }
}

public class InvoiceRepository
{
    public void Save(Invoice invoice)
    {
        Console.WriteLine($"Invoice saved in Database with amount {invoice.Amount} and calculated"+
        $" {invoice.CalculateInvoice()} tax amount saved");
    }
}

public class InvoicePrinter
{
    public void PrintInvoice(Invoice invoice)
    {
        Console.WriteLine($"Invoice with {invoice.CalculateInvoice()} amount + tax printed");
    }
}