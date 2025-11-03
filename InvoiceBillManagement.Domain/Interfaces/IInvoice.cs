using InvoiceBillManagement.Domain.Enums;
namespace InvoiceBillManagement.Domain.Interfaces
{
    public interface IInvoice
    {
        string Id { get; set; }
        string InvoiceNumber { get; set; }
        string ClientName { get; set; }
        string ClientEmail { get; set; }
        DateTime IssueDate { get; set; }
        DateTime DueDate { get; set; }
        IEnumerable<IInvoiceItems> Items { get; set; }
        decimal Amount { get; }
        InvoiceStatus Status { get; set; }
        string? Description { get; set; }

        DateTime CreatedAt { get; set; }
        DateTime UpdatedAt { get; set; }
    }
}
