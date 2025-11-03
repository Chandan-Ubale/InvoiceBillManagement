using MongoDB.Driver;
using Microsoft.Extensions.Options;
using InvoiceBillManagement.Infrastructure.Settings;
using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.Infrastructure.Database
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase  _database;
        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }
        public IMongoCollection<Invoice> Invoices => _database.GetCollection<Invoice>("InvoiceCollection");
    }
}
