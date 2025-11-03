using InvoiceBillManagement.Application.Interfaces;
using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;

namespace InvoiceBillManagement.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<IEnumerable<Invoice>> getAllInvoiceAsync() =>
            await _invoiceRepository.getAllInvoice();

        public async Task<Invoice> getInvoiceByInvoiceNumberAsync(string invoiceNumber) =>
            await _invoiceRepository.getByInvoiceNumber(invoiceNumber);

        public async Task<Invoice?> getLastInvoiceAsync() =>
            await _invoiceRepository.getLastInvoice();

        public async Task createInvoiceAsync(Invoice invoice) =>
            await _invoiceRepository.createInvoice(invoice);

        public async Task updateInvoiceAsync(string invoiceNumber, Invoice invoice) =>
            await _invoiceRepository.updateInvoice(invoiceNumber, invoice);

        public async Task deleteInvoiceAsync(string invoiceNumber) =>
            await _invoiceRepository.deleteInvoice(invoiceNumber);
    }
}
