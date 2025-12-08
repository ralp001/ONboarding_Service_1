using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.Documents.Commands
{
    public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Guid>
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IParentGuardianRepository _parentRepository;
        private readonly IAdmissionApplicationRepository _applicationRepository;

        public UploadDocumentCommandHandler(
            IDocumentRepository documentRepository,
            IParentGuardianRepository parentRepository,
            IAdmissionApplicationRepository applicationRepository)
        {
            _documentRepository = documentRepository;
            _parentRepository = parentRepository;
            _applicationRepository = applicationRepository;
        }

        public async Task<Guid> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
        {
            // 1. Authorization/Existence Checks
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

            // 2. Business Rule: Check for existing document of this type
            var existingDoc = await _documentRepository.GetDocumentByTypeAndApplicationAsync(request.ApplicationId, request.Type);

            if (existingDoc != null)
            {
                // Option A: Update the existing document's path and reset status to PendingReview
                existingDoc.StoragePath = request.StoragePath;
                existingDoc.FileName = request.FileName;
                existingDoc.Status = DocumentVerificationStatus.PendingReview;
                await _documentRepository.UpdateAsync(existingDoc);
                return existingDoc.Id;
            }

            // 3. Create New Document Entity
            var newDocument = new Document
            {
                AdmissionApplicationId = request.ApplicationId,
                Type = request.Type,
                StoragePath = request.StoragePath,
                FileName = request.FileName,
                Status = DocumentVerificationStatus.PendingReview // Default state for new uploads
            };

            newDocument = await _documentRepository.AddAsync(newDocument);

            //Update Application Status if it was waiting for documents (e.g., from Submitted to DocumentVerification)
            if (application.Status < AdmissionApplicationStatus.DocumentVerification)
            {
                application.Status = AdmissionApplicationStatus.DocumentVerification;
                await _applicationRepository.UpdateAsync(application);
            }

            return newDocument.Id;
        }
    }
}