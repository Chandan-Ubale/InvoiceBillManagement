namespace InvoiceBillManagement.Domain.Interfaces
{
    public interface IInvoiceItems
    {

        string ItemName { get; set; }
        int Quantity { get; set; }
        decimal UnitPrice { get; set; }
        decimal Total { get; }


    }
}
