using MediatR;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.Documents.Commands
{
    public class UploadDocumentCommand : IRequest<Guid>
    {
        public Guid ParentGuardianId { get; set; } // Auth check
        public Guid ApplicationId { get; set; }
        public DocumentType Type { get; set; }
        public string StoragePath { get; set; } = string.Empty; // Placeholder for file location
        public string FileName { get; set; } = string.Empty;
    }
}