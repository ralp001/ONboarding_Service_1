using MediatR;
using Onboarding.Application.Interfaces;
using BCrypt.Net;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.ParentGuardians.Commands
{
    // The handler now returns a string (the JWT) instead of a Guid
    public class LoginParentCommandHandler : IRequestHandler<LoginParentCommand, string>
    {
        private readonly IParentGuardianRepository _parentRepository;
        private readonly ITokenService _tokenService; // <--- INJECTED

        public LoginParentCommandHandler(IParentGuardianRepository parentRepository, ITokenService tokenService)
        {
            _parentRepository = parentRepository;
            _tokenService = tokenService;
        }

        public async Task<string> Handle(LoginParentCommand request, CancellationToken cancellationToken)
        {
            var parent = await _parentRepository.GetByEmailAsync(request.Email);

            if (parent == null || !BCrypt.Net.BCrypt.Verify(request.Password, parent.PasswordHash))
            {
                throw new Exception("Invalid email or password.");
            }

            // Generate and return the JWT
            // Note: We use the simple role "Parent" here; a real system might use an enum or lookup.
            return _tokenService.GenerateToken(parent.Id, parent.Email, "Parent");
        }
    }
}