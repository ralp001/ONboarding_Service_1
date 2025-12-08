public interface IFinancialService
{
    // 1. Returns a Task<bool>
    Task<bool> HasPaidEnrollmentDeposit(Guid parentGuardianId);

    // 2. Returns a Task<decimal>
    Task<decimal> GetOutstandingBalance(Guid parentGuardianId);
}