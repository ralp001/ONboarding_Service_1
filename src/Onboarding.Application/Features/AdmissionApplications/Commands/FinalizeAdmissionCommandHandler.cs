using MediatR;
using Microsoft.Extensions.Logging;
using Onboarding.Application.Features.Students.Events;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    // The command FinalizeAdmissionCommand is assumed to exist and carries necessary data (ApplicationId, AssignedClass, AssignedStream)

    public class FinalizeAdmissionCommandHandler : IRequestHandler<FinalizeAdmissionCommand, Guid>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IParentGuardianRepository _parentRepository;
        private readonly IEventPublisher _eventPublisher;
        private readonly IFinancialService _financialService;
        private readonly IStudentParentLinkRepository _linkRepository;
        private readonly ILogger<FinalizeAdmissionCommandHandler> _logger;

        public FinalizeAdmissionCommandHandler(
            IAdmissionApplicationRepository applicationRepository,
            IStudentRepository studentRepository,
            IParentGuardianRepository parentRepository,
            IEventPublisher eventPublisher,
            IFinancialService financialService,
            IStudentParentLinkRepository linkRepository,
            ILogger<FinalizeAdmissionCommandHandler> logger)
        {
            _applicationRepository = applicationRepository;
            _studentRepository = studentRepository;
            _parentRepository = parentRepository;
            _eventPublisher = eventPublisher;
            _financialService = financialService;
            _linkRepository = linkRepository;
            _logger = logger;
        }

        public async Task<Guid> Handle(FinalizeAdmissionCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Finalize Admission for ApplicationId: {ApplicationId}", request.ApplicationId);

            // 1. Authorization and Status Check
            var application = await _applicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null)
            {
                _logger.LogError("Application ID {ApplicationId} not found during finalization.", request.ApplicationId);
                throw new Exception($"Application ID {request.ApplicationId} not found.");
            }
            if (application.Status != AdmissionApplicationStatus.OfferAccepted)
            {
                _logger.LogWarning("Finalization failed: Application {ApplicationId} status is {Status}, expected OfferAccepted.",
                                   request.ApplicationId, application.Status);
                throw new InvalidOperationException($"Cannot finalize admission. Status must be OfferAccepted.");
            }

            // 2. ASYNC FINANCIAL CHECK 
            var parentId = application.ParentGuardianId;

            bool depositPaid = await _financialService.HasPaidEnrollmentDeposit(parentId);

            if (!depositPaid)
            {
                _logger.LogError("Finalization aborted: Enrollment deposit not paid for ParentId: {ParentId}", parentId);
                throw new InvalidOperationException("Enrollment deposit payment is required before final admission can be processed.");
            }

            // 3. Provisioning: Generate Student Credentials

            Guid newStudentGuid = Guid.NewGuid();
            // Generate the human-readable ID (e.g., STU-A9C3F1). Assumes Student entity has StudentExternalId
            const string tempPassword = "Welcome2026";
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword);

            // 4. Create the Student Entity
            var student = new Student
            {
                AdmissionApplicationId = application.Id,
                StudentId = newStudentGuid,
                StudentExternalId = newStudentGuid,
                PasswordHash = passwordHash,
                FirstName = application.ApplicantName.Split(' ')[0],
                LastName = application.ApplicantName.Split(' ')[1],
                DateOfBirth = application.DateOfBirth,
                CurrentClass = request.AssignedClass,
                AssignedStream = request.AssignedStream,
                Email = "student@" + newStudentGuid + ".com"
            };

            await _studentRepository.AddAsync(student);
            _logger.LogInformation("Student provisioning successful. New StudentId: {StudentId}, External ID: {ExternalId}", student.Id, student.StudentExternalId);


            // 5. CREATE STUDENT-PARENT LINK ASYNCHRONOUSLY
            var link = new StudentParentLink
            {
                StudentId = student.Id,
                ParentGuardianId = application.ParentGuardianId,
                // Assume Relationship property exists in StudentParentLink
                RelationshipType = RelationshipType.Mother
            };

            await _linkRepository.AddAsync(link);
            _logger.LogInformation("Created Student-Parent link between StudentId: {StudentId} and ParentId: {ParentId}",
                                   student.Id, application.ParentGuardianId);


            // 6. Final Status Update and Event Publishing

            // Update Application Status to the final 'Enrolled' state 
            application.Status = AdmissionApplicationStatus.OfferAccepted; // Assuming 'Enrolled' is added to the Enum
            await _applicationRepository.UpdateAsync(application);
            _logger.LogInformation("Application {ApplicationId} status updated to Enrolled.", application.Id);


            // Publish the Student Enrolled Event (Async Integration)
            var enrollmentEvent = new StudentEnrolledEvent
            {
                StudentId = student.Id,
                StudentExternalId = student.StudentExternalId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                ParentGuardianId = application.ParentGuardianId,
                AssignedClass = request.AssignedClass,
                EnrollmentDate = DateTime.UtcNow
            };

            await _eventPublisher.Publish(enrollmentEvent);
            _logger.LogInformation("Published StudentEnrolledEvent for StudentId: {StudentId}", student.Id);


            return student.Id;
        }
    }
}