using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    // The command the parent sends after logging in to start the process.
    public class SubmitApplicationCommand : IRequest<Guid>
    {
        // --- Required Auth/Audit Field ---
        public Guid ParentGuardianId { get; set; } // Must be authenticated ID

        // --- Applicant Biodata ---
        public string ApplicantName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string DesiredClass { get; set; } = string.Empty; // e.g., "JS1", "SS1"
        public string ApplicantEmail { get; set; } = string.Empty; // Used for initial notification

        // --- NIGERIAN-SPECIFIC FIELDS ---
        public NigerianStates StateOfOrigin { get; set; }

        // --- Stream Selection (Conditional) ---
        public AcademicStream? DesiredStream { get; set; } // Nullable, only required for SS classes
    }
}