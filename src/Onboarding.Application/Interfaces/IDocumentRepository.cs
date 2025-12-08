using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    public interface IDocumentRepository : IAsyncRepository<Document>
    {
   
        Task<Document?> GetDocumentByTypeAndApplicationAsync(Guid applicationId, DocumentType type);

        Task<bool> AreAllDocumentsVerifiedAsync(Guid applicationId);
    }
}