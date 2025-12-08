using Onboarding.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    public interface IInterviewRepository : IAsyncRepository<Interview>
    {
        Task<Interview?> GetByApplicationIdAsync(Guid applicationId);
    }
}