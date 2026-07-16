using FluentValidation;
using Szeits.Application.Features.Vacancies.DTOs;

namespace Szeits.Application.Features.Vacancies.Validators;

public class CreateVacancyRequestValidator : AbstractValidator<CreateVacancyRequest>
{
    public CreateVacancyRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.OpeningsCount).GreaterThanOrEqualTo(1);
        RuleFor(x => x.ClosingDate).GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).When(x => x.ClosingDate is not null);
        RuleFor(x => x)
            .Must(x => x.MinSalary is null || x.MaxSalary is null || x.MinSalary <= x.MaxSalary)
            .WithMessage("Minimum salary must not exceed maximum salary.")
            .WithName("Salary");
        RuleFor(x => x)
            .Must(x => x.MinExperienceYears is null || x.MaxExperienceYears is null || x.MinExperienceYears <= x.MaxExperienceYears)
            .WithMessage("Minimum experience must not exceed maximum experience.")
            .WithName("Experience");
    }
}

public class UpdateVacancyRequestValidator : AbstractValidator<UpdateVacancyRequest>
{
    public UpdateVacancyRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.OpeningsCount).GreaterThanOrEqualTo(1);
        RuleFor(x => x.ClosingDate).GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).When(x => x.ClosingDate is not null);
        RuleFor(x => x)
            .Must(x => x.MinSalary is null || x.MaxSalary is null || x.MinSalary <= x.MaxSalary)
            .WithMessage("Minimum salary must not exceed maximum salary.")
            .WithName("Salary");
        RuleFor(x => x)
            .Must(x => x.MinExperienceYears is null || x.MaxExperienceYears is null || x.MinExperienceYears <= x.MaxExperienceYears)
            .WithMessage("Minimum experience must not exceed maximum experience.")
            .WithName("Experience");
    }
}
