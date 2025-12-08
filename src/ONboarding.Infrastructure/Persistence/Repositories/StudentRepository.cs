using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Persistence.Repositories
{
    public class StudentRepository : AsyncRepository<Student>, IStudentRepository
    {
        public StudentRepository(OnboardingDbContext dbContext) : base(dbContext)
        {
        }

        // Implementation of the specialized method required for student login
        public async Task<Student?> GetByStudentIdAsync(Guid studentId)
        {
            // StudentId is the unique login username
            return await _dbContext.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId);
        }
    }
}