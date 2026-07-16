using FluentValidation;
using Szeits.Application.Features.Interviews.DTOs;

namespace Szeits.Application.Features.Interviews.Validators;

public class CreateInterviewRequestValidator : AbstractValidator<CreateInterviewRequest>
{
    public CreateInterviewRequestValidator()
    {
        RuleFor(x => x.JobApplicationId).GreaterThan(0);
        RuleFor(x => x.Round).GreaterThan(0);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 480);
        RuleFor(x => x.PrimaryInterviewerEmployeeId).GreaterThan(0);
    }
}

public class RecordInterviewFeedbackRequestValidator : AbstractValidator<RecordInterviewFeedbackRequest>
{
    public RecordInterviewFeedbackRequestValidator()
    {
        RuleFor(x => x.Feedback).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
    }
}
