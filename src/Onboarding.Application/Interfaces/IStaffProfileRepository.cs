using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    public interface IStaffProfileRepository : IAsyncRepository<StaffProfile>
    {
        // Specialized method required for Staff Login
        Task<StaffProfile?> GetByEmailAsync(string email);

        // Optional: Method to check staff roles for authorization later
        Task<bool> IsStaffInRoleAsync(Guid staffId, string role);
    }
}