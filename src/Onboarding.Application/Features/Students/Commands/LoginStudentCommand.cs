using MediatR;

namespace Onboarding.Application.Features.Students.Commands
{
    public class LoginStudentCommand : IRequest<Guid>
    {
        public string StudentId { get; set; } = string.Empty; // Username field
        public string Password { get; set; } = string.Empty;
    }
}