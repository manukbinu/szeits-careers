using FluentValidation;
using Szeits.Application.Features.Employees.DTOs;

namespace Szeits.Application.Features.Employees.Validators;

public class DirectAddEmployeeRequestValidator : AbstractValidator<DirectAddEmployeeRequest>
{
    public DirectAddEmployeeRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(150);
    }
}

public class ConvertToEmployeeRequestValidator : AbstractValidator<ConvertToEmployeeRequest>
{
    public ConvertToEmployeeRequestValidator()
    {
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(150);
    }
}
