using BookingOderApi.Application.Constants;
using BookingOderApi.Application.DTOs.Products;
using FluentValidation;

namespace BookingOderApi.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequestDto>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(150).WithMessage("Product name must not exceed 150 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stock must be greater than or equal to 0.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("Image URL must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }
}

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequestDto>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(150).WithMessage("Product name must not exceed 150 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stock must be greater than or equal to 0.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("Image URL must not exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }
}

public class ProductQueryValidator : AbstractValidator<ProductQueryDto>
{
    public ProductQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(150).WithMessage("Search keyword must not exceed 150 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category id must be greater than 0.")
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.SortBy)
            .Must(x => x.Equals(ProductSortFields.Name, StringComparison.OrdinalIgnoreCase)
                       || x.Equals(ProductSortFields.Price, StringComparison.OrdinalIgnoreCase))
            .WithMessage($"SortBy must be '{ProductSortFields.Name}' or '{ProductSortFields.Price}'.");

        RuleFor(x => x.SortDirection)
            .Must(x => x.Equals(SortDirections.Asc, StringComparison.OrdinalIgnoreCase)
                       || x.Equals(SortDirections.Desc, StringComparison.OrdinalIgnoreCase))
            .WithMessage($"SortDirection must be '{SortDirections.Asc}' or '{SortDirections.Desc}'.");
    }
}
