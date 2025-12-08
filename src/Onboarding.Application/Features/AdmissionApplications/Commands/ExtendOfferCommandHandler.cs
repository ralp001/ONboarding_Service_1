using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class ExtendOfferCommandHandler : IRequestHandler<ExtendOfferCommand, Unit>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IStaffProfileRepository _staffRepository;
        private readonly INotificationService _notificationService;

        public ExtendOfferCommandHandler(
            IAdmissionApplicationRepository applicationRepository,
            IStaffProfileRepository staffRepository,
            INotificationService notificationService)
        {
            _applicationRepository = applicationRepository;
            _staffRepository = staffRepository;
            _notificationService = notificationService;
        }

        public async Task<Unit> Handle(ExtendOfferCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization and Existence Checks
            var staff = await _staffRepository.GetByIdAsync(request.StaffId);
            if (staff == null)
            {
                throw new Exception("Unauthorized: Staff ID not found.");
            }

            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);
            if (application == null)
            {
                throw new Exception($"Application ID {request.ApplicationId} not found.");
            }

            // 2. Business Rule: Status Must Be Awaiting Decision
            if (application.Status != AdmissionApplicationStatus.AwaitingDecision)
            {
                throw new Exception($"Cannot extend offer. Application status is currently {application.Status}.");
            }

            // 3. Business Rule: Stream Assignment Validation (Nigerian School Constraint)
            bool isSeniorSecondary = application.DesiredClass.StartsWith("SS", StringComparison.OrdinalIgnoreCase);

            if (isSeniorSecondary && request.AssignedStream == null)
            {
                throw new Exception("Assigned stream is mandatory for Senior Secondary (SS) placements.");
            }
            // If the class is JS, the assigned stream must be ignored (or default to NULL)

            // 4. Update Application Status and Record Decision
            application.Status = AdmissionApplicationStatus.OfferExtended;
            application.DecisionDate = DateTime.UtcNow;
            
            await _applicationRepository.UpdateAsync(application);

            // 5. Notification: Inform Parent that an Offer has been Extended
            // Placeholder: Retrieve Parent's Email (as done in previous handlers)
            string parentEmail = "parent@example.com";

            await _notificationService.SendOfferExtensionNotification(parentEmail, application.ApplicantName);

            return Unit.Value;
        }
    }
}