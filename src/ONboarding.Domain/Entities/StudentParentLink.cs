using Onboarding.Domain.Enums;

namespace Onboarding.Domain.Entities
{
    // Many-to-Many linking entity between Student and ParentGuardian
    public class StudentParentLink
    {
        public Guid StudentId { get; set; }
        public Guid ParentGuardianId { get; set; }

        // Define the relationship type (e.g., Mother, Father, Guardian) for clarity
        public RelationshipType RelationshipType { get; set; }

        // Navigation properties
        public Student Student { get; set; } = default!;
        public ParentGuardian ParentGuardian { get; set; } = default!;
    }
}