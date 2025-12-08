using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Queries
{
    public class GetApplicationStatusQueryHandler : IRequestHandler<GetApplicationStatusQuery, ApplicationStatusDto>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;

        public GetApplicationStatusQueryHandler(IAdmissionApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        public async Task<ApplicationStatusDto> Handle(GetApplicationStatusQuery request, CancellationToken cancellationToken)
        {
            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null)
            {
                throw new Exception($"Application ID {request.ApplicationId} not found.");
            }

            // Map Entity to DTO
            var dto = new ApplicationStatusDto
            {
                ApplicationId = application.Id,
                ApplicantName = application.ApplicantName,
                Status = application.Status,
                LastUpdated = application.DecisionDate ?? application.SubmissionDate,
                // Simple logic to show the user what to do next
                NextActionRequired = GetNextAction(application.Status)
            };

            return dto;
        }

        private string GetNextAction(AdmissionApplicationStatus status)
        {
            return status switch
            {
                AdmissionApplicationStatus.DocumentVerification => "Staff are reviewing your documents.",
                AdmissionApplicationStatus.ReadyForInterview => "Schedule an interview.",
                AdmissionApplicationStatus.OfferExtended => "Accept or decline the admission offer.",
                _ => "Check back soon for updates."
            };
        }
    }
}