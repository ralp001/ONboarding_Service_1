using FluentValidation;

namespace Onboarding.Application.Features.ParentGuardians.Commands
{
    public class RegisterParentCommandValidator : AbstractValidator<RegisterParentCommand>
    {
        public RegisterParentCommandValidator()
        {
            // Rule 1: First Name is required and must be short
            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(50).WithMessage("First Name cannot exceed 50 characters.");

            // Rule 2: Email format must be valid
            RuleFor(p => p.Email)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            // Rule 3: Password constraints
            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

            // Rule 4: Password confirmation
            RuleFor(p => p.ConfirmPassword)
                .Equal(p => p.Password).WithMessage("The password and confirmation password do not match.");
        }
    }
}