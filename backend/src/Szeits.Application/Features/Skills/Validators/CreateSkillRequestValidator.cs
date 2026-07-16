using FluentValidation;
using Szeits.Application.Features.Skills.DTOs;

namespace Szeits.Application.Features.Skills.Validators;

public class CreateSkillRequestValidator : AbstractValidator<CreateSkillRequest>
{
    public CreateSkillRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Category).MaximumLength(50);
    }
}
