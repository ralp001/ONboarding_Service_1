using Onboarding.Domain.Entities;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    /// <summary>
    /// Repository contract for managing the StudentParentLink junction entity.
    /// </summary>
    public interface IStudentParentLinkRepository
    {
       
        Task AddAsync(StudentParentLink link);

        // You could add methods for querying the relationship later, e.g.:
        // Task<bool> IsLinkedAsync(Guid studentId, Guid parentId);
    }
}