
using Onboarding.Domain.Enums;
using ONboarding.Domain.Common;

namespace Onboarding.Domain.Entities
{
    // Represents an individual enrolled student, provisioned after successful admission.
    public class Student : BaseEntity
    {
        // --- STUDENT IDENTITY (Login Credentials) ---
        public Guid StudentId { get; set; } // Unique ID used as the login username
        public string PasswordHash { get; set; } = string.Empty; // Local student password hash

        // --- PERSONAL DATA ---
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;

        // --- ENROLLMENT/ACADEMIC DATA ---
        public string CurrentClass { get; set; } = string.Empty;
        public Guid StudentExternalId { get; set; }
        public AcademicStream? AssignedStream { get; set; } // The actual stream they were placed in

        // --- RELATIONSHIPS ---
        // Link to the Application that led to their enrollment (for audit)
        public Guid AdmissionApplicationId { get; set; }

        // Navigation property to link to Parent(s) (via a linking table, if multiple)
        public ICollection<StudentParentLink> ParentLinks { get; set; } = new List<StudentParentLink>();
    }
}