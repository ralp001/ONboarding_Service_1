using FluentValidation;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class SubmitApplicationCommandValidator : AbstractValidator<SubmitApplicationCommand>
    {
        public SubmitApplicationCommandValidator()
        {
            // Rule 1: ParentGuardianId must be a valid GUID.
            RuleFor(c => c.ParentGuardianId)
                .NotEmpty().WithMessage("Parent ID is required for submission.");
            //.Must(id => Guid.TryParse(id, out _)).WithMessage("Parent ID must be a valid unique identifier.");

            // Rule 2: Applicant Name is required.
            RuleFor(c => c.ApplicantName)
                .NotEmpty().WithMessage("Applicant name is required.")
                .MaximumLength(100).WithMessage("Applicant name cannot exceed 100 characters.");

            // Rule 3: Date of Birth must be in the past (Applicant cannot be born tomorrow).
            RuleFor(c => c.DateOfBirth)
                .LessThan(DateTime.Today).WithMessage("Date of Birth must be in the past.");

            // Rule 4: Desired Class must be specified.
            RuleFor(c => c.DesiredClass)
                .NotEmpty().WithMessage("Desired Class (e.g., JS1, SS1) is required.");

            // Rule 5: Conditional Validation for Academic Stream
            // If the DesiredClass is an 'SS' class (SS1, SS2, SS3), the DesiredStream must be provided.
            When(c => c.DesiredClass.StartsWith("SS", StringComparison.OrdinalIgnoreCase), () =>
            {
                RuleFor(c => c.DesiredStream)
                    .NotNull().WithMessage("Desired Stream is required for Secondary School classes (SS1-SS3).");
            });
        }

        // Custom validation method
        private bool BeAValidGuid(string id)
        {
            return Guid.TryParse(id, out _);
        }
    }
}