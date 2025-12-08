using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Persistence;
using ONboarding.Infrastructure.Persistence; // Assuming this is where your DbContext is
using System.Threading.Tasks;

namespace ONboarding.Infrastructure.Persistence.Repositories // Ensure this namespace matches your project structure
{
    public class StudentParentLinkRepository : IStudentParentLinkRepository
    {
        private readonly OnboardingDbContext _dbContext;

        public StudentParentLinkRepository(OnboardingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(StudentParentLink link)
        {
            // Simple Add operation for the junction table
            await _dbContext.StudentParentLinks.AddAsync(link);
            await _dbContext.SaveChangesAsync();
        }

        // Other necessary IStudentParentLinkRepository methods would go here
    }
}