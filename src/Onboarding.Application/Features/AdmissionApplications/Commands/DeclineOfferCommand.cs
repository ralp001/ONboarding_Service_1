using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class DeclineOfferCommand : IRequest<Unit>
    {
        public Guid ParentGuardianId { get; set; }
        public Guid ApplicationId { get; set; }
    }

    // Handler Implementation (Simplified):
    public class DeclineOfferCommandHandler : IRequestHandler<DeclineOfferCommand, Unit>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IParentGuardianRepository _parentRepository;
        public DeclineOfferCommandHandler(IAdmissionApplicationRepository applicationRepository, IParentGuardianRepository parentRepository)
        {
            _applicationRepository = applicationRepository;
            _parentRepository = parentRepository;
        }
        
        public async Task<Unit> Handle(DeclineOfferCommand request, CancellationToken cancellationToken)
        {
            var parent = await _applicationRepository.GetByIdAsync(request.ApplicationId);
            if (parent == null)
            {
                throw new UnauthorizedAccessException("Unauthorized: Parent ID not found.");
            }

            // Fetch the Application
            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);

            // Check if the Application exists OR if the parent owns the application (Ownership check)
            if (application == null || application.ParentGuardianId != request.ParentGuardianId)
            {
                throw new UnauthorizedAccessException("Application not found or access denied.");
            }
           

            application.Status = AdmissionApplicationStatus.OfferDeclined;
            await _applicationRepository.UpdateAsync(application);

            return Unit.Value;
        }
    }
}