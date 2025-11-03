using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<Invoice>> getAllInvoiceAsync();
        Task<Invoice> getInvoiceByInvoiceNumberAsync(string invoiceNumber);
        Task createInvoiceAsync(Invoice invoice);
        Task updateInvoiceAsync(string id, Invoice invoice);
        Task deleteInvoiceAsync(string id);
        Task<Invoice?> getLastInvoiceAsync();
    }
}
