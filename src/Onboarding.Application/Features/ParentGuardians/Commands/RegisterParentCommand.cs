using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.ParentGuardians.Commands
{
    public class RegisterParentCommand : IRequest<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Raw password input
        public string ConfirmPassword { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ResidentialAddress { get; set; } = string.Empty;
        public NigerianStates StateOfResidence { get; set; }
    }
}