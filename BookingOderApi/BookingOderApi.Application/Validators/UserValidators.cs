using BookingOderApi.Application.DTOs.Users;
using FluentValidation;

namespace BookingOderApi.Application.Validators;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequestDto>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MaximumLength(50).WithMessage("Username must not exceed 50 characters.")
            .Matches("^[a-zA-Z0-9._-]+$").WithMessage("Username can only contain letters, numbers, dot, underscore and hyphen.");

        RuleFor(x => x.RoleId)
            .GreaterThan(0).WithMessage("Role is required.");
    }
}

public class UserQueryValidator : AbstractValidator<UserQueryDto>
{
    public UserQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search keyword must not exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}
