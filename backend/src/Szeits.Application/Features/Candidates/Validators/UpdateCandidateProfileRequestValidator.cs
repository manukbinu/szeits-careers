using FluentValidation;
using Szeits.Application.Features.Candidates.DTOs;

namespace Szeits.Application.Features.Candidates.Validators;

public class UpdateCandidateProfileRequestValidator : AbstractValidator<UpdateCandidateProfileRequest>
{
    public UpdateCandidateProfileRequestValidator()
    {
        RuleFor(x => x.LinkedInUrl).Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.LinkedInUrl)).WithMessage("Enter a valid URL.");
        RuleFor(x => x.PortfolioUrl).Must(BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.PortfolioUrl)).WithMessage("Enter a valid URL.");
        RuleFor(x => x.YearsOfExperience).GreaterThanOrEqualTo(0).When(x => x.YearsOfExperience is not null);
        RuleFor(x => x.NoticePeriodDays).GreaterThanOrEqualTo(0).When(x => x.NoticePeriodDays is not null);

        RuleForEach(x => x.Education).ChildRules(education =>
        {
            education.RuleFor(e => e.InstitutionName).NotEmpty();
            education.RuleFor(e => e.Degree).NotEmpty();
            education.RuleFor(e => e).Must(e => e.EndDate is null || e.EndDate >= e.StartDate).WithMessage("End date must be after start date.");
        });

        RuleForEach(x => x.Experience).ChildRules(experience =>
        {
            experience.RuleFor(e => e.CompanyName).NotEmpty();
            experience.RuleFor(e => e.JobTitle).NotEmpty();
            experience.RuleFor(e => e).Must(e => e.EndDate is null || e.EndDate >= e.StartDate).WithMessage("End date must be after start date.");
        });

        RuleForEach(x => x.Certifications).ChildRules(certification =>
        {
            certification.RuleFor(c => c.Name).NotEmpty();
            certification.RuleFor(c => c.IssuingOrganization).NotEmpty();
        });
    }

    private static bool BeAValidUrl(string? url) => Uri.TryCreate(url, UriKind.Absolute, out _);
}
