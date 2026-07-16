using FluentValidation;
using Szeits.Application.Features.Applications.DTOs;

namespace Szeits.Application.Features.Applications.Validators;

public class CreateApplicationRequestValidator : AbstractValidator<CreateApplicationRequest>
{
    public CreateApplicationRequestValidator()
    {
        RuleFor(x => x.VacancySlug).NotEmpty();
        RuleFor(x => x.CoverLetter).MaximumLength(5000);
    }
}

public class UpdateApplicationStatusRequestValidator : AbstractValidator<UpdateApplicationStatusRequest>
{
    public UpdateApplicationStatusRequestValidator()
    {
        RuleFor(x => x.RejectionReason).NotEmpty().When(x => x.NewStatus == Szeits.Domain.Enums.ApplicationStatus.Rejected)
            .WithMessage("A rejection reason is required when rejecting an application.");
    }
}
