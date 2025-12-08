using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    /// <summary>
    /// Contract for reading and writing immutable audit and history records for admission applications.
    /// </summary>
    public interface IAdmissionApplicationHistoryRepository
    {
        /// <summary>
        /// Retrieves all history records for a specific admission application ID.
        /// </summary>
        /// <param name="applicationId">The ID of the application.</param>
        /// <returns>A list of history records.</returns>
        Task<List<AdmissionApplicationHistoryRecord>> GetHistoryByApplicationIdAsync(Guid applicationId);

        /// <summary>
        /// Adds a new, immutable history record to the persistence store.
        /// </summary>
        /// <param name="record">The history record to add.</param>
        Task AddAsync(AdmissionApplicationHistoryRecord record);
    }
}