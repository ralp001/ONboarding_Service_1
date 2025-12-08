using MediatR;

namespace Onboarding.Application.Features.ParentGuardians.Commands
{
    // Returns the ParentGuardianId on successful authentication
    public class LoginParentCommand : IRequest<string>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}