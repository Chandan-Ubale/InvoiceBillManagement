using InvoiceBillManagement.Domain.Entities;
namespace InvoiceBillManagement.Domain.Interfaces
{
    public interface IInvoiceQueryRepository
    {
        Task<IEnumerable<Invoice>> getAllInvoice();
        Task<Invoice> getInvoiceByInvoiceNumber(string InvoiceNumber);
        Task<Invoice?> getLastInvoiceIndex();
    }
}
