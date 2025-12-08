using Onboarding.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    public interface IAdmissionApplicationRepository : IAsyncRepository<AdmissionApplication>
    {
       
        Task<bool> HasActiveApplicationAsync(Guid parentGuardianId);

       
        Task<AdmissionApplication?> GetApplicationWithDetailsAsync(Guid applicationId);
    }
}