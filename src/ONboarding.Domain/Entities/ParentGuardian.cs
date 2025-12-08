using Onboarding.Domain.Enums;
using ONboarding.Domain.Common;

namespace Onboarding.Domain.Entities
{
    // The account of the user responsible for managing the application.
    public class ParentGuardian : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string ResidentialAddress { get; set; } = string.Empty;
        public NigerianStates StateOfResidence { get; set; }
        public ICollection<StudentParentLink> StudentLinks { get; set; } = new List<StudentParentLink>();
    }
}