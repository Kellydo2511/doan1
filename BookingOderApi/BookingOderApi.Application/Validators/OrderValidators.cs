using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Domain.Enums;
using FluentValidation;

namespace BookingOderApi.Application.Validators;

public class CreateCustomerOrderRequestValidator : AbstractValidator<CreateCustomerOrderRequestDto>
{
    public CreateCustomerOrderRequestValidator()
    {
        RuleFor(x => x.TableNumber)
            .GreaterThan(0).WithMessage("Table number is required.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one product.");

        RuleForEach(x => x.Items).SetValidator(new CreateOrderItemRequestValidator());

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequestDto>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one product.");

        RuleForEach(x => x.Items).SetValidator(new CreateOrderItemRequestValidator());

        RuleFor(x => x.TableNumber)
            .GreaterThan(0).WithMessage("Table number must be greater than 0.")
            .When(x => x.TableNumber.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequestDto>
{
    public CreateOrderItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}

public class OrderQueryValidator : AbstractValidator<OrderQueryDto>
{
    public OrderQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(50).WithMessage("Search keyword must not exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.Status)
            .Must(BeValidStatus!)
            .WithMessage("Status must be Pending, Paid or Cancelled.")
            .When(x => !string.IsNullOrWhiteSpace(x.Status));
    }

    private static bool BeValidStatus(string status)
    {
        return Enum.TryParse<OrderStatus>(status, true, out _);
    }
}
