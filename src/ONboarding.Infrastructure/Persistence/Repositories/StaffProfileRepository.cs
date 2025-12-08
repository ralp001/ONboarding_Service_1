using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class StaffProfileRepository : AsyncRepository<StaffProfile>, IStaffProfileRepository
    {
        public StaffProfileRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // Implementation of the specialized method required for staff login
        public async Task<StaffProfile?> GetByEmailAsync(string email)
        {
            return await _dbContext.StaffProfiles
                .FirstOrDefaultAsync(s => s.Email == email);
        }

        // Implementation of the optional method defined in the interface for authorization checks
        public async Task<bool> IsStaffInRoleAsync(Guid staffId, string role)
        {
            return await _dbContext.StaffProfiles
                .AnyAsync(s => s.Id == staffId && s.Role == role);
        }
    }
}