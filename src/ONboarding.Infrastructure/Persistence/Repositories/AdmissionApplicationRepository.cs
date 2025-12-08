using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class AdmissionApplicationRepository : AsyncRepository<AdmissionApplication>, IAdmissionApplicationRepository
    {
        public AdmissionApplicationRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // Implementation of the specialized method to prevent duplicate/active applications
        public async Task<bool> HasActiveApplicationAsync(Guid parentGuardianId)
        {
            // Check for any application that is NOT yet finalized (OfferAccepted, Declined, or Rejected)
            return await _dbContext.AdmissionApplications
                .AnyAsync(a => a.ParentGuardianId == parentGuardianId &&
                                a.Status != AdmissionApplicationStatus.OfferDeclined &&
                                a.Status != AdmissionApplicationStatus.Rejected &&
                                a.Status != AdmissionApplicationStatus.OfferAccepted); // OfferAccepted status means the process is essentially over
        }

        // Implementation of the specialized method to fetch application details with related entities
        public async Task<AdmissionApplication?> GetApplicationWithDetailsAsync(Guid applicationId)
        {
            // Eager loading for the Documents and Interview details
            return await _dbContext.AdmissionApplications
                .Include(a => a.RequiredDocuments)
                .Include(a => a.InterviewDetails)
                .FirstOrDefaultAsync(a => a.Id == applicationId);
        }
    }
}