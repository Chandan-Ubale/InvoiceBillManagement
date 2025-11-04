using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;
using InvoiceBillManagement.Infrastructure.Database;
using MongoDB.Driver;

namespace InvoiceBillManagement.Infrastructure.Repositories
{
    public class InvoiceCommandRepositories : IInvoiceCommandRepository
    {
        private readonly IMongoCollection<Invoice> _invoices;

        public InvoiceCommandRepositories(MongoDbContext _dbContext)
        {
            _invoices = _dbContext.Invoices;
        }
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
