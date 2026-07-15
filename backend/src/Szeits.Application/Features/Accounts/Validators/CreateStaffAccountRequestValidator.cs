using FluentValidation;
using Szeits.Application.Features.Accounts.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.Application.Features.Accounts.Validators;

public class CreateStaffAccountRequestValidator : AbstractValidator<CreateStaffAccountRequest>
{
    public CreateStaffAccountRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(role => role is RoleNames.HR or RoleNames.Admin)
            .WithMessage($"Role must be '{RoleNames.HR}' or '{RoleNames.Admin}'.");
    }
}
