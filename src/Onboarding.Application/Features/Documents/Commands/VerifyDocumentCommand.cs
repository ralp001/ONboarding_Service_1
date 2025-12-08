using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.Documents.Commands
{
    // Command executed by staff to verify a document
    public class VerifyDocumentCommand : IRequest<Unit> // Unit signifies no return value needed
    {
        public Guid StaffId { get; set; } // The ID of the staff member performing the action (Audit)
        public Guid DocumentId { get; set; }
        public DocumentVerificationStatus NewStatus { get; set; } // Must be Verified or Rejected
        public string? Notes { get; set; }
    }
}