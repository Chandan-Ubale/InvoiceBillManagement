using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;
using InvoiceBillManagement.Infrastructure.Database;
using MongoDB.Driver;

namespace InvoiceBillManagement.Infrastructure.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly IMongoCollection<Invoice> _invoices;

        public InvoiceRepository(MongoDbContext mongoDbContext)
        {
            _invoices = mongoDbContext.Invoices;
        }

        public async Task<IEnumerable<Invoice>> getAllInvoice() =>
            await _invoices.Find(_ => true).ToListAsync();

        public async Task<Invoice> getByInvoiceNumber(string invoiceNumber) =>
            await _invoices.Find(i => i.InvoiceNumber == invoiceNumber).FirstOrDefaultAsync();

        public async Task<Invoice?> getLastInvoice() =>
            await _invoices.Find(_ => true)
                .SortByDescending(i => i.CreatedAt)
                .FirstOrDefaultAsync();

        public async Task createInvoice(Invoice invoice) =>
            await _invoices.InsertOneAsync(invoice);

        public async Task updateInvoice(string invoiceNumber, Invoice invoice)
        {
            var filter = Builders<Invoice>.Filter.Eq(i => i.InvoiceNumber, invoiceNumber);
            await _invoices.ReplaceOneAsync(filter, invoice);
        }

        public async Task deleteInvoice(string invoiceNumber) =>
            await _invoices.DeleteOneAsync(i => i.InvoiceNumber == invoiceNumber);
    }
}
