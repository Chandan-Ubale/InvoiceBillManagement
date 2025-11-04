using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;
using InvoiceBillManagement.Infrastructure.Database;
using MongoDB.Driver;

namespace InvoiceBillManagement.Infrastructure.Repositories
{
    public class InvoiceQueryRepositories : IInvoiceQueryRepository
    {
        private readonly IMongoCollection<Invoice> _invoices;

        public InvoiceQueryRepositories(MongoDbContext _dbContext)
        {
            _invoices = _dbContext.Invoices;
        }
        public async Task<IEnumerable<Invoice>> getAllInvoice() =>
          await _invoices.Find(_ => true).ToListAsync();

        public async Task<Invoice> getInvoiceByInvoiceNumber(string InvoiceNumber) =>
             await _invoices.Find(i => i.InvoiceNumber == InvoiceNumber).FirstOrDefaultAsync();

        public async Task<Invoice?> getLastInvoiceIndex() =>
            await _invoices.Find(_ => true)
                .SortByDescending(i => i.CreatedAt)
                .FirstOrDefaultAsync();

    }
}
