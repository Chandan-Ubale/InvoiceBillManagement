using InvoiceBillManagement.Domain.Entities;
namespace InvoiceBillManagement.Domain.Interfaces
{
    public interface IInvoiceCommandRepository
    {
        Task createInvoice(Invoice invoice);
        Task updateInvoice(string InvoiceNumber, Invoice invoice);
        Task deleteInvoice(string InvoiceNumber);
    }
}
