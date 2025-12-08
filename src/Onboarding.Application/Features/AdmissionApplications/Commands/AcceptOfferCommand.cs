using MediatR;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class AcceptOfferCommand : IRequest<Unit> 
    {
        public Guid ParentGuardianId { get; set; } 
        public Guid ApplicationId { get; set; }
        
    }
}