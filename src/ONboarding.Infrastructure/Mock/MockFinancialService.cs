// Inside Onboarding.Infrastructure/Mocks/MockFinancialService.cs
using Onboarding.Application.Interfaces;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Onboarding.Infrastructure.Mocks
{
    public class MockFinancialService : IFinancialService
    {
        private readonly ILogger<MockFinancialService> _logger;

        public MockFinancialService(ILogger<MockFinancialService> logger)
        {
            _logger = logger;
        }

        public Task<bool> HasPaidEnrollmentDeposit(Guid parentGuardianId)
        {
            _logger.LogWarning("MOCK: Skipping real financial check. Assuming payment is TRUE for Parent: {ParentId}", parentGuardianId);
            return Task.FromResult(true); // Always return TRUE to let finalization proceed
        }

        public Task<decimal> GetOutstandingBalance(Guid parentGuardianId)
        {
            return Task.FromResult(0.00m);
        }
    }
}