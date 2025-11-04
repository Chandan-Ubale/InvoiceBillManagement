using InvoiceBillManagement.Domain.Enums;
using InvoiceBillManagement.Domain.Interfaces;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceBillManagement.Domain.Entities
{
    public class Invoice : IInvoice, IAggregateRoot
    {
        [BsonId]
        [BsonRepresentationAttribute(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        [BsonElement("InvoiceNumber")]
        public string InvoiceNumber { get; set; } = string.Empty;
        [BsonElement("ClientName")]
        public string ClientName { get; set; } = string.Empty;
        [BsonElement("ClientEmail")]
        public string ClientEmail { get; set; } = string.Empty;
        [BsonElement("IssueDate")]
        public DateTime IssueDate { get; set; } = DateTime.Now;
        [BsonElement("DueDate")]
        public DateTime DueDate { get; set; }
        [BsonElement("Items")]
        public List<InvoiceItems> Items { get; set; } = new();
        IEnumerable<IInvoiceItems> IInvoice.Items
        {
            get => Items;
            set => Items = value.Cast<InvoiceItems>().ToList();
        }
        [BsonElement("Amount")]
        public decimal Amount => Items.Sum(i => i.Total);
        [BsonElement("Status")]
        [BsonRepresentation(BsonType.String)]
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        [BsonElement("Description")]
        public string? Description { get; set; }
        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [BsonElement("ModifiedOn")]
        public DateTime UpdatedAt { get; set; }
    }

    public interface IAggregateRoot { }
}
