using Microsoft.EntityFrameworkCore;
using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    // Contract for database interaction
    public interface IOnboardingDbContext
    {
        DbSet<ParentGuardian> ParentGuardians { get; set; }
        DbSet<Student> Students { get; set; }
        DbSet<AdmissionApplication> AdmissionApplications { get; set; }
        DbSet<Document> Documents { get; set; }
        DbSet<Interview> Interviews { get; set; }
        DbSet<StudentParentLink> StudentParentLinks { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}