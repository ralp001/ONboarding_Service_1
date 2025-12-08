
using ONboarding.Domain.Common;

namespace Onboarding.Domain.Entities
{
    // A minimal profile for internal staff members (Admin, Interviewer)
    public class StaffProfile : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Example of a minimal role identifier for auditing/authorization
        public string Role { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}