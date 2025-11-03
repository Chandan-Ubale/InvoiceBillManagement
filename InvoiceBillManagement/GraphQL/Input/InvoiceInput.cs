using InvoiceBillManagement.Domain.Enums;

namespace InvoiceBillManagement.GraphQL.Inputs
{
    public class InvoiceInput
    {
        public string? ClientName { get; set; }
        public string? ClientEmail { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public List<InvoiceItemInput>? Items { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; } = InvoiceStatus.Pending.ToString();
    }

    public class InvoiceItemInput
    {
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
