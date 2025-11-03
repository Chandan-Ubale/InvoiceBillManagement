using FluentValidation;
using HotChocolate.Subscriptions;
using InvoiceBillManagement.Application.Interfaces;
using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.GraphQL.Inputs;

namespace InvoiceBillManagement.GraphQL.Mutation
{
    public class InvoiceMutation
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IValidator<Invoice> _validator;
        private readonly ITopicEventSender _eventSender;

        public InvoiceMutation(IInvoiceService invoiceService, IValidator<Invoice> validator,ITopicEventSender eventSender)
        {
            _invoiceService = invoiceService;
            _validator = validator;
            _eventSender = eventSender;
        }


        public async Task<Invoice> createInvoice(InvoiceInput invoiceInput)
        {
            var lastInvoice = await _invoiceService.getLastInvoiceAsync();

            string newInvoiceNumber = "INV-001";
            if (lastInvoice != null && !string.IsNullOrEmpty(lastInvoice.InvoiceNumber))
            {
                var lastNumber = int.Parse(lastInvoice.InvoiceNumber.Replace("INV-", ""));
                newInvoiceNumber = $"INV-{(lastNumber + 1).ToString("D3")}";
            }

            var invoice = new Invoice
            {
                InvoiceNumber = newInvoiceNumber,
                ClientName = invoiceInput.ClientName!,
                ClientEmail = invoiceInput.ClientEmail!,
                IssueDate = invoiceInput.IssueDate ?? DateTime.Now,
                DueDate = invoiceInput.DueDate ?? DateTime.Now.AddDays(7),
                Items = invoiceInput.Items!.Select(i => new InvoiceItems
                {
                    ItemName = i.ItemName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                Description = invoiceInput.Description,
                Status = !string.IsNullOrEmpty(invoiceInput.Status)
                    ? Enum.Parse<Domain.Enums.InvoiceStatus>(invoiceInput.Status, ignoreCase: true)
                    : Domain.Enums.InvoiceStatus.Pending,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var result = _validator.Validate(invoice);
            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            await _invoiceService.createInvoiceAsync(invoice);
            await _eventSender.SendAsync("InvoiceCreated", invoice);
            return invoice;
        }

        public async Task<Invoice> updateInvoice(string invoiceNumber, InvoiceInput invoiceInput)
        {
            var existingInvoice = await _invoiceService.getInvoiceByInvoiceNumberAsync(invoiceNumber);
            if (existingInvoice == null)
                throw new Exception("Invoice not found");

            if (!string.IsNullOrEmpty(invoiceInput.ClientName))
                existingInvoice.ClientName = invoiceInput.ClientName;

            if (!string.IsNullOrEmpty(invoiceInput.ClientEmail))
                existingInvoice.ClientEmail = invoiceInput.ClientEmail;

            if (invoiceInput.IssueDate.HasValue)
                existingInvoice.IssueDate = invoiceInput.IssueDate.Value;

            if (invoiceInput.DueDate.HasValue)
                existingInvoice.DueDate = invoiceInput.DueDate.Value;

            if (invoiceInput.Items != null && invoiceInput.Items.Any())
                existingInvoice.Items = invoiceInput.Items.Select(i => new InvoiceItems
                {
                    ItemName = i.ItemName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList();

            if (!string.IsNullOrEmpty(invoiceInput.Description))
                existingInvoice.Description = invoiceInput.Description;

            if (!string.IsNullOrEmpty(invoiceInput.Status))
            {
                existingInvoice.Status = Enum.Parse<Domain.Enums.InvoiceStatus>(
                    invoiceInput.Status, ignoreCase: true
                );
            }


            existingInvoice.UpdatedAt = DateTime.Now;

            var result = _validator.Validate(existingInvoice);
            if (!result.IsValid)
                throw new ValidationException(result.Errors);
            await _invoiceService.updateInvoiceAsync(invoiceNumber, existingInvoice);
            await _eventSender.SendAsync("InvoiceUpdated", existingInvoice);
            return existingInvoice;
        }

        public async Task<bool> deleteInvoice(string invoiceNumber)
        {
            await _invoiceService.deleteInvoiceAsync(invoiceNumber);
            await _eventSender.SendAsync("InvoiceDeleted", invoiceNumber);
            return true;
        }
    }
}
