using InvoiceBillManagement.Application.Interfaces;
using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;

namespace InvoiceBillManagement.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceCommandRepository _commandRepo;
        private readonly IInvoiceQueryRepository _queryRepo;

        public InvoiceService(IInvoiceCommandRepository commandRepo,IInvoiceQueryRepository queryRepo)
        {
            _commandRepo = commandRepo;
            _queryRepo = queryRepo;
        }

        public async Task<IEnumerable<Invoice>> getAllInvoiceAsync() =>
            await _queryRepo.getAllInvoice();

        public async Task<Invoice> getInvoiceByInvoiceNumberAsync(string invoiceNumber) =>
            await _queryRepo.getInvoiceByInvoiceNumber(invoiceNumber);

        public async Task<Invoice?> getLastInvoiceAsync() =>
            await _queryRepo.getLastInvoiceIndex();

        public async Task createInvoiceAsync(Invoice invoice) =>
            await _commandRepo.createInvoice(invoice);

        public async Task updateInvoiceAsync(string invoiceNumber, Invoice invoice) =>
            await _commandRepo.updateInvoice(invoiceNumber, invoice);

        public async Task deleteInvoiceAsync(string invoiceNumber) =>
            await _commandRepo.deleteInvoice(invoiceNumber);
    }
}
