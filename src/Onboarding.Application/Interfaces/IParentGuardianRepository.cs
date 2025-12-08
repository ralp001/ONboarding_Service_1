using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    public interface IParentGuardianRepository : IAsyncRepository<ParentGuardian>
    {
        // Specialized method required for Parent Login/Registration check
        Task<ParentGuardian?> GetByEmailAsync(string email);
    }
}