using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    public interface IStudentRepository : IAsyncRepository<Student>
    {
        // Specialized method required for Student Login
        Task<Student?> GetByStudentIdAsync(Guid studentId);
    }
}