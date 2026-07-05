using BookingOderApi.Application.DTOs.Payments;
using BookingOderApi.Domain.Enums;
using FluentValidation;

namespace BookingOderApi.Application.Validators;

public class CreatePaymentRequestValidator : AbstractValidator<CreatePaymentRequestDto>
{
    public CreatePaymentRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0).WithMessage("Order is required.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("Payment method is required.")
            .Must(BeValidPaymentMethod!)
            .WithMessage("Payment method must be Cash or BankTransfer.");
    }

    private static bool BeValidPaymentMethod(string method)
    {
        return Enum.TryParse<PaymentMethod>(method, true, out _);
    }
}
