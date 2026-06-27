using FluentValidation;
namespace POS.Application.Modules.Invoices.Commands.CreateStandardB2BInvoice;
public class CreateStandardB2BInvoiceCommandValidator : AbstractValidator<CreateStandardB2BInvoiceCommand>
{
    public CreateStandardB2BInvoiceCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Lines).NotNull().NotEmpty();
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).NotEmpty();
            line.RuleFor(l => l.Description).NotEmpty().MaximumLength(500);
            line.RuleFor(l => l.Quantity).GreaterThan(0);
            line.RuleFor(l => l.UnitPrice).GreaterThanOrEqualTo(0);
            line.RuleFor(l => l.TaxRate).InclusiveBetween(0, 1);
        });
    }
}
