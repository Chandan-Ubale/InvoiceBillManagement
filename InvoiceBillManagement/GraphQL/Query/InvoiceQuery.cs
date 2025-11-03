using InvoiceBillManagement.Application.Interfaces;
using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.GraphQL.Query
{
    public class InvoiceQuery
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceQuery(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [UseFiltering]
        [UseSorting]
        public async Task<IEnumerable<Invoice>> getAllInvoice()
        {
            return await _invoiceService.getAllInvoiceAsync();
        }

        public async Task<Invoice?> getInvoiceByNumber(string invoiceNumber)
        {
            return await _invoiceService.getInvoiceByInvoiceNumberAsync(invoiceNumber);
        }
    }
}
