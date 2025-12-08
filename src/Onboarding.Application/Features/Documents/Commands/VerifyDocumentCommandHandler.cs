using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.Documents.Commands
{
    public class VerifyDocumentCommandHandler : IRequestHandler<VerifyDocumentCommand, Unit>
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IAdmissionApplicationRepository _applicationRepository;
        private readonly IStaffProfileRepository _staffRepository;

        public VerifyDocumentCommandHandler(
            IDocumentRepository documentRepository,
            IAdmissionApplicationRepository applicationRepository,
            IStaffProfileRepository staffRepository)
        {
            _documentRepository = documentRepository;
            _applicationRepository = applicationRepository;
            _staffRepository = staffRepository;
        }

        public async Task<Unit> Handle(VerifyDocumentCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization and Existence Checks

            // Ensure the staff member exists (basic audit/authorization)
            var staff = await _staffRepository.GetByIdAsync(request.StaffId);
            if (staff == null)
            {
                throw new Exception("Unauthorized: Staff ID not found.");
            }

            // Retrieve the specific document
            var document = await _documentRepository.GetByIdAsync(request.DocumentId);
            if (document == null)
            {
                throw new Exception($"Document with ID {request.DocumentId} not found.");
            }

            // 2. Update Document Status (Staff Action)
            document.Status = request.NewStatus;
            document.VerificationDate = DateTime.UtcNow;
            document.VerifiedByStaffId = request.StaffId; // Record the auditor
            document.VerificationNotes = request.Notes;

            await _documentRepository.UpdateAsync(document);

            // 3. Workflow Progression Check (CRITICAL LOGIC)

            // Check if ALL documents required for this application are now verified.
            bool allVerified = await _documentRepository.AreAllDocumentsVerifiedAsync(document.AdmissionApplicationId);

            if (allVerified)
            {
                // Retrieve the main application aggregate
                var application = await _applicationRepository.GetByIdAsync(document.AdmissionApplicationId);

                if (application != null && application.Status < AdmissionApplicationStatus.ReadyForInterview)
                {
                    // If all documents are clear, move the main application status forward.
                    application.Status = AdmissionApplicationStatus.ReadyForInterview;
                    await _applicationRepository.UpdateAsync(application);
                }
            }

            return Unit.Value; // Successful action with no data returned
        }
    }
}