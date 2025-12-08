using MediatR;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class ExtendOfferCommand : IRequest<Unit> // Returns no data, just confirms action
    {
        public Guid StaffId { get; set; } // The decision-maker (Audit)
        public Guid ApplicationId { get; set; }

        // Phase 3 Requirement: Final placement decision
        public AcademicStream AssignedStream { get; set; }
    }
}