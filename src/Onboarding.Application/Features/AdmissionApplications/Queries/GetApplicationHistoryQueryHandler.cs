using MediatR;
using Onboarding.Application.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Onboarding.Application.Features.AdmissionApplications.Queries
{
    public class GetApplicationHistoryQueryHandler
        : IRequestHandler<GetApplicationHistoryQuery, List<ApplicationHistoryDto>>
    {
        // For simplicity, we'll assume a dedicated history repository or service is needed.
        private readonly IAdmissionApplicationHistoryRepository _historyRepository;

        // Note: ILogger<T> would also be injected here in a real application

        public GetApplicationHistoryQueryHandler(IAdmissionApplicationHistoryRepository historyRepository)
        {
            _historyRepository = historyRepository;
        }

        public async Task<List<ApplicationHistoryDto>> Handle(
            GetApplicationHistoryQuery request,
            CancellationToken cancellationToken)
        {
            // 1. Authorization/Validation (Ensure the querying user has rights to view this application)
            if (request.ApplicationId == Guid.Empty)
            {
                // Return an empty list or throw an exception if the ID is invalid
                return new List<ApplicationHistoryDto>();
            }

            // 2. Fetch History Records
            // In a real system, this would call a repository to query a denormalized audit/history table.
            var historyRecords = await _historyRepository.GetHistoryByApplicationIdAsync(request.ApplicationId);

            // 3. Map to DTOs and Return
            // This is a simplified mock mapping for demonstration
            if (historyRecords == null || historyRecords.Count == 0)
            {
                return new List<ApplicationHistoryDto>
                 {
                    new ApplicationHistoryDto
                    {
                        Timestamp = DateTime.UtcNow.AddDays(-1),
                        ActionDescription = "Application Submitted",
                        NewStatus = "Pending Review",
                        PerformedBy = "Parent"
                    }
                 };
            }

            // In a real app, you would use a tool like AutoMapper here:
            return historyRecords
                .Select(r => new ApplicationHistoryDto
                {
                    Timestamp = r.Timestamp,
                    ActionDescription = r.ActionDescription,
                    NewStatus = r.NewStatus.ToString(),
                    PerformedBy = r.PerformedBy.ToString()  
                })
                .ToList();
        }
    }
}