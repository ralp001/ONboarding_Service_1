using Onboarding.Domain.Enums;
using ONboarding.Domain.Common;
using System.Reflection.Metadata;

namespace Onboarding.Domain.Entities
{
    // The core workflow aggregate root
    public class AdmissionApplication : BaseEntity
    {
        // --- RELATIONSHIP & AUDIT ---
        public Guid ParentGuardianId { get; set; } // Link to the submitting parent account
        public DateTime SubmissionDate { get; set; }

        // --- APPLICANT BIODATA ---
        public string ApplicantName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string DesiredClass { get; set; } = string.Empty; // e.g., "JS1", "SS1"
        public NigerianStates StateOfOrigin { get; set; }
        public AcademicStream? DesiredStream { get; set; } // Only required for SS classes (SS1-SS3)

        // --- WORKFLOW STATUS & DECISION ---
        public AdmissionApplicationStatus Status { get; set; } = AdmissionApplicationStatus.PendingSubmission;
        public DateTime? DecisionDate { get; set; }

        // --- NAVIGATION PROPERTIES (Relationships to Sub-Entities) ---
        public ICollection<Document> RequiredDocuments { get; set; } = new List<Document>();
        public Interview? InterviewDetails { get; set; } // One-to-One or One-to-Zero relationship
    }
}