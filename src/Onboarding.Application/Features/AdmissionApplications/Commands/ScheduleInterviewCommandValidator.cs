using FluentValidation;
using System;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class ScheduleInterviewCommandValidator : AbstractValidator<ScheduleInterviewCommand>
    {
        public ScheduleInterviewCommandValidator()
        {
            // Rule 1: Application ID must be provided and valid.
            RuleFor(c => c.ApplicationId)
                .NotEmpty().WithMessage("Application ID is required.");

            // Rule 2: Interviewer ID (Staff ID) must be provided.
            RuleFor(c => c.StaffId)
                .NotEmpty().WithMessage("Interviewer Staff ID is required.");

            // Rule 3: Scheduled time must be in the future.
            RuleFor(c => c.ScheduledTime)
                .NotEmpty().WithMessage("Scheduled Time must be provided.")
                .GreaterThan(DateTime.UtcNow.AddMinutes(5)).WithMessage("Interview must be scheduled for a time at least 5 minutes in the future.");

            // Rule 4: Duration must be reasonable.
            RuleFor(c => c.DurationMinutes)
                .InclusiveBetween(15, 90).WithMessage("Interview duration must be between 15 and 90 minutes.");
        }
    }
}