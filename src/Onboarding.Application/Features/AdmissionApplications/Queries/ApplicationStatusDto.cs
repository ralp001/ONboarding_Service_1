using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Queries
{
    public class ApplicationStatusDto
    {
        public Guid ApplicationId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public AdmissionApplicationStatus Status { get; set; }
        public DateTime LastUpdated { get; set; }
        public string? NextActionRequired { get; set; }
    }
}