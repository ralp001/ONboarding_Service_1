using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class ParentGuardianRepository : AsyncRepository<ParentGuardian>, IParentGuardianRepository
    {
        public ParentGuardianRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // Implementation of the specialized method required for login/registration check
        public async Task<ParentGuardian?> GetByEmailAsync(string email)
        {
            return await _dbContext.ParentGuardians
                .FirstOrDefaultAsync(p => p.Email == email);
        }
    }
}