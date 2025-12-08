using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using ONboarding.Infrastructure.Persistence; // Assuming this is where your ApplicationDbContext is
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Onboarding.Infrastructure.Persistence;

namespace ONboarding.Infrastructure.Persistence.Repositories // Ensure this namespace matches your infrastructure project structure
{
    public class ApplicationHistoryRepository : IAdmissionApplicationHistoryRepository
    {
        private readonly OnboardingDbContext _dbContext;

        public ApplicationHistoryRepository(OnboardingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Adds a new, immutable history record to the persistence store.
        /// </summary>
        /// <param name="record">The history record to add.</param>
        public async Task AddAsync(AdmissionApplicationHistoryRecord record)
        {
            // Adding history records does not require tracking entities.
            await _dbContext.AdmissionApplicationHistory.AddAsync(record);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves all history records for a specific admission application ID, ordered by timestamp.
        /// </summary>
        /// <param name="applicationId">The ID of the application.</param>
        /// <returns>A list of history records.</returns>
        public async Task<List<AdmissionApplicationHistoryRecord>> GetHistoryByApplicationIdAsync(Guid applicationId)
        {
            return await _dbContext.AdmissionApplicationHistory
                .Where(r => r.ApplicationId == applicationId)
                .OrderBy(r => r.Timestamp) // Order chronologically
                .AsNoTracking() // Read-only query, no need for tracking
                .ToListAsync();
        }
    }
}