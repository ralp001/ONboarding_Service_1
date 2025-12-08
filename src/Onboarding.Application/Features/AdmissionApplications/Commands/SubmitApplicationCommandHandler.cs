using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class SubmitApplicationCommandHandler : IRequestHandler<SubmitApplicationCommand, Guid>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IParentGuardianRepository _parentRepository;
        private readonly INotificationService _notificationService; // (Phase 2, Step 10 dependency)

        public SubmitApplicationCommandHandler(
            IAdmissionApplicationRepository applicationRepository,
            IParentGuardianRepository parentRepository,
            INotificationService notificationService)
        {
            _applicationRepository = applicationRepository;
            _parentRepository = parentRepository;
            _notificationService = notificationService;
        }

        public async Task<Guid> Handle(SubmitApplicationCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization/Existence Check
            // We ensure the ID passed in the command is a valid, existing parent account.
            var parent = await _parentRepository.GetByIdAsync(request.ParentGuardianId);
            if (parent == null)
            {
                throw new Exception("Unauthorized: Parent/Guardian ID not found.");
            }

            // 2. Business Rule Validation: Stream Selection (Nigerian School Constraint)
            // If the desired class starts with "SS", the stream MUST be provided.
            bool isSeniorSecondary = request.DesiredClass.StartsWith("SS", StringComparison.OrdinalIgnoreCase);

            if (isSeniorSecondary && request.DesiredStream == null)
            {
                throw new Exception("Stream selection is mandatory for Senior Secondary (SS) classes.");
            }
            if (!isSeniorSecondary && request.DesiredStream != null)
            {
                // Ignore stream preference if applying for JS class, as it's not applicable yet.
                request.DesiredStream = null;
            }

            // 3. Create the Admission Application Record
            var application = new AdmissionApplication
            {
                // Linkage
                ParentGuardianId = request.ParentGuardianId,
                SubmissionDate = DateTime.UtcNow,

                // Biodata
                ApplicantName = request.ApplicantName,
                DateOfBirth = request.DateOfBirth,
                DesiredClass = request.DesiredClass,
                StateOfOrigin = request.StateOfOrigin,
                DesiredStream = request.DesiredStream,

                // Status Transition
                Status = AdmissionApplicationStatus.Submitted
            };

            application = await _applicationRepository.AddAsync(application);

            // 4. Notification (Phase 2, Step 10 - Implementation pending)
            // This is a placeholder call for sending a confirmation email.
            await _notificationService.SendApplicationSubmissionConfirmation(
                application.Id,
                request.ApplicantEmail,
                request.ApplicantName);

            return application.Id;
        }
    }
}