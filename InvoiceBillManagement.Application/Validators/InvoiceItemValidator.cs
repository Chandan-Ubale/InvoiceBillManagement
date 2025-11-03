using FluentValidation;
using InvoiceBillManagement.Domain.Entities;

namespace InvoiceBillManagement.Application.Validators
{
    public class InvoiceItemValidator : AbstractValidator<InvoiceItems>
    {
        public InvoiceItemValidator()
        {
            RuleFor(x => x.ItemName).NotEmpty();
            RuleFor(x => x.Quantity).GreaterThan(0);
            RuleFor(x => x.UnitPrice).GreaterThan(0);
        }
    }
}
