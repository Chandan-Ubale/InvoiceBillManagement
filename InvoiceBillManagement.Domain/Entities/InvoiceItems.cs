using InvoiceBillManagement.Domain.Interfaces;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceBillManagement.Domain.Entities
{
    public class InvoiceItems : IInvoiceItems
    {
        [BsonElement("ItemName")]
        public string ItemName { get; set; } = string.Empty;
        [BsonElement("Quantity")]
        public int Quantity { get; set; }
        [BsonElement("UnitPrice")]
        public decimal UnitPrice { get; set; }
        [BsonIgnore]
        public decimal Total => Quantity * UnitPrice;
    }
}
