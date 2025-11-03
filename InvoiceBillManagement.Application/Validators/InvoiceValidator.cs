using FluentValidation;
using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.Application.Validators
{
    public class InvoiceValidator : AbstractValidator<Invoice>
    {
        public InvoiceValidator()
        {
            RuleFor(x => x.InvoiceNumber).NotEmpty();
            RuleFor(x => x.ClientName).NotEmpty();
            RuleFor(x => x.ClientEmail).NotEmpty();
            RuleFor(x => x.DueDate).GreaterThan(x => x.IssueDate);
            RuleForEach(x => x.Items).SetValidator(new InvoiceItemValidator() as IValidator<InvoiceItems>);
        }
    }
}
