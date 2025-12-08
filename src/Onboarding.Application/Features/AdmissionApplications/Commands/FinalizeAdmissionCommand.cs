using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    
    public class FinalizeAdmissionCommand : IRequest<Guid> // Returns the new StudentId
    {
        public Guid ApplicationId { get; set; }

        // Final placement details determined by staff decision:
        public string AssignedClass { get; set; } = string.Empty; // e.g., "JS1", "SS1"
        public AcademicStream? AssignedStream { get; set; } // Nullable for JS classes
    }
}