using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class AcceptOfferCommandHandler : IRequestHandler<AcceptOfferCommand, Unit>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IParentGuardianRepository _parentRepository;

        public AcceptOfferCommandHandler(
            IAdmissionApplicationRepository applicationRepository,
            IParentGuardianRepository parentRepository)
        {
            _applicationRepository = applicationRepository;
            _parentRepository = parentRepository;
        }

        public async Task<Unit> Handle(AcceptOfferCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization and Existence Checks
            var parent = await _parentRepository.GetByIdAsync(request.ParentGuardianId);
            if (parent == null)
            {
                throw new Exception("Unauthorized: Parent ID not found.");
            }

            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);
            if (application == null || application.ParentGuardianId != request.ParentGuardianId)
            {
                // Ensure the parent owns the application
                throw new Exception("Application not found or access denied.");
            }

            // 2. Business Rule: Status Must Be OfferExtended
            if (application.Status != AdmissionApplicationStatus.OfferExtended)
            {
                throw new Exception($"Cannot accept offer. Status is {application.Status}, not OfferExtended.");
            }

            // 3. Update Application Status
            application.Status = AdmissionApplicationStatus.OfferAccepted;
            await _applicationRepository.UpdateAsync(application);

            return Unit.Value;
        }
    }
}