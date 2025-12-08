using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class DocumentRepository : AsyncRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // 1. Checks if a document of a specific type has already been uploaded for an application.
        public async Task<Document?> GetDocumentByTypeAndApplicationAsync(Guid applicationId, DocumentType type)
        {
            return await _dbContext.Documents
                .FirstOrDefaultAsync(d => d.AdmissionApplicationId == applicationId &&
                                          d.Type == type);
        }

        // 2. CRITICAL LOGIC: Checks if all required documents for an application are VERIFIED.
        public async Task<bool> AreAllDocumentsVerifiedAsync(Guid applicationId)
        {
            
            var documents = await _dbContext.Documents
                .Where(d => d.AdmissionApplicationId == applicationId)
                .ToListAsync();

            // 2. If there are no documents, the application cannot proceed (unless no documents are required,
            // which we assume is not the case for an admissions application).
            if (!documents.Any())
            {
                return false;
            }

            // 3. Check if ANY document has a status of PendingReview or Rejected.
            // If any document is NOT Verified, the result is false.
            return !documents.Any(d => d.Status != DocumentVerificationStatus.Verified);

            // In a real system, you would compare the list of documents uploaded (documents) 
            // against a predefined list of documents required for the target class (e.g., JS1)
            // stored in a configuration table.
        }
    }
}