using Onboarding.Domain.Enums;
using ONboarding.Domain.Common;

namespace Onboarding.Domain.Entities
{
    // Tracks a specific required file and its verification status
    public class Document : BaseEntity
    {
        // --- RELATIONSHIP ---
        public Guid AdmissionApplicationId { get; set; } // Link back to the main application

        // --- DOCUMENT METADATA ---
        public DocumentType Type { get; set; } // e.g., BirthCertificate, Transcript
        public string StoragePath { get; set; } = string.Empty; // URL or path to the stored file
        public string FileName { get; set; } = string.Empty;

        // --- VERIFICATION STATUS ---
        public DocumentVerificationStatus Status { get; set; } = DocumentVerificationStatus.PendingReview;

        // --- AUDIT TRAIL ---
        public Guid? VerifiedByStaffId { get; set; } // StaffProfile ID of the person who approved/rejected it
        public DateTime? VerificationDate { get; set; }
        public string? VerificationNotes { get; set; }

        // Navigation properties
        public AdmissionApplication Application { get; set; } = default!;
        public StaffProfile? VerifiedByStaff { get; set; }
    }
}