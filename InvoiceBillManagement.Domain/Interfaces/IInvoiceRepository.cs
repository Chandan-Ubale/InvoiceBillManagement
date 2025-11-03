using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.Domain.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> getAllInvoice();
        Task<Invoice> getByInvoiceNumber(string invoiceNumber);
        Task<Invoice?> getLastInvoice();
        Task createInvoice(Invoice invoice);
        Task updateInvoice(string invoiceNumber, Invoice invoice);
        Task deleteInvoice(string invoiceNumber);
    }
}
