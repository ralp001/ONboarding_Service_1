using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using BCrypt.Net; // <--- ADDED: Necessary for production-ready hashing
// REMOVED: using System.Security.Cryptography; 
// REMOVED: using System.Text;

namespace Onboarding.Application.Features.ParentGuardians.Commands
{
    public class RegisterParentCommandHandler : IRequestHandler<RegisterParentCommand, Guid>
    {
        private readonly IParentGuardianRepository _parentRepository;

        public RegisterParentCommandHandler(IParentGuardianRepository parentRepository)
        {
            _parentRepository = parentRepository;
        }

        public async Task<Guid> Handle(RegisterParentCommand request, CancellationToken cancellationToken)
        {
            // 1. Check for existing user
            var existingParent = await _parentRepository.GetByEmailAsync(request.Email);
            if (existingParent != null)
            {
                throw new Exception("Account already exists with this email.");
            }

            // 2. Hash the password (CRITICAL SECURITY STEP)
            // FIX: Using BCrypt.Net.BCrypt.HashPassword() generates a secure, salted hash 
            // that is compatible with the BCrypt.Net.BCrypt.Verify() used in the Login handler.
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 3. Create the Domain Entity
            var parent = new ParentGuardian
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                // ... (other properties) ...
                PasswordHash = passwordHash // Now stores the correctly formatted BCrypt hash
            };

            // 4. Persist the entity
            parent = await _parentRepository.AddAsync(parent);
            return parent.Id;
        }
    }
}