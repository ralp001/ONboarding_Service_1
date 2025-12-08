using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class InterviewRepository : AsyncRepository<Interview>, IInterviewRepository
    {
        public InterviewRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // Implementation of the specialized method to fetch the interview record linked to a specific application.
        public async Task<Interview?> GetByApplicationIdAsync(Guid applicationId)
        {
            // Since the Interview entity has a foreign key pointing to AdmissionApplicationId,
            // we can use this to find the single scheduled interview.
            return await _dbContext.Interviews
                .FirstOrDefaultAsync(i => i.AdmissionApplicationId == applicationId);
        }
    }
}