using MediatR;
using Onboarding.Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Onboarding.Application.Features.StaffProfiles.Commands
{
    public class LoginStaffCommandHandler : IRequestHandler<LoginStaffCommand, Guid>
    {
        // Dependency: We use the specialized repository for staff data access.
        private readonly IStaffProfileRepository _staffRepository;

        public LoginStaffCommandHandler(IStaffProfileRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }

        public async Task<Guid> Handle(LoginStaffCommand request, CancellationToken cancellationToken)
        {
            // 1. Find the staff user by Email
            var staff = await _staffRepository.GetByEmailAsync(request.Email);
            if (staff == null)
            {
                throw new Exception("Invalid credentials.");
            }

            // 2. Hash the incoming password for comparison
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            string inputHash = Convert.ToBase64String(bytes);

            // 3. Compare hashes
            if (staff.PasswordHash != inputHash)
            {
                throw new Exception("Invalid credentials.");
            }

            // Success: Staff is authenticated. Returns their GUID Id.
            return staff.Id;
        }
    }
}