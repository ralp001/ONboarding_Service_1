using MediatR;
using System;

namespace Onboarding.Application.Features.StaffProfiles.Commands
{
    public class LoginStaffCommand : IRequest<Guid>
    {
        public string Email { get; set; } = string.Empty; // Username field
        public string Password { get; set; } = string.Empty;
    }
}