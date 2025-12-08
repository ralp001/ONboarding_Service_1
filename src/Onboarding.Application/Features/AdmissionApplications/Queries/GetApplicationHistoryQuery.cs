using MediatR;
using System;
using System.Collections.Generic;

namespace Onboarding.Application.Features.AdmissionApplications.Queries
{
    
    public class GetApplicationHistoryQuery : IRequest<List<ApplicationHistoryDto>>
    {
        public Guid ApplicationId { get; set; }
    }

    public class ApplicationHistoryDto
    {
        public DateTime Timestamp { get; set; }
        public string ActionDescription { get; set; } // e.g., "Document Verified", "Offer Extended"
        public string NewStatus { get; set; } // e.g., "Pending Interview", "OfferAccepted"
        public string PerformedBy { get; set; } // e.g., "Parent", "Staff User ID 101"
    }
}