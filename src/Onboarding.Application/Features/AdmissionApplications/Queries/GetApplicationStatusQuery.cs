using MediatR;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Queries
{
    // The query returns a custom DTO to avoid exposing the full entity.
    public class GetApplicationStatusQuery : IRequest<ApplicationStatusDto>
    {
        public Guid ApplicationId { get; set; }
    }
}