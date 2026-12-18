using FluentValidation;
using InventorySales.Application.DTOs;

namespace InventorySales.Application.Validators;

public class CreateSalesInvoiceDtoValidator : AbstractValidator<CreateSalesInvoiceDto>
{
    public CreateSalesInvoiceDtoValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200).WithMessage("Customer name cannot exceed 200 characters.");

        RuleFor(x => x.PaymentType)
            .Must(p => p == "Cash" || p == "Credit" || p == "Card")
            .WithMessage("Payment type must be Cash, Credit, or Card.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .GreaterThan(0).WithMessage("Product ID is required.");
            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
        });
    }
}