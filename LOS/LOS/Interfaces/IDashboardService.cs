namespace LOS.Interfaces
{
    public interface IDashboardService
    {
        int GetRejectedLoans();
        int GetDisbursedLoans();
        int GetTotalCustomers();
        int GetEligibleCustomers();
        int GetPendingLoanReviews();
        int GetApprovedLoans();
        decimal GetTotalDisbursedAmount();
        string GetEligibilityStatus(int customerId);
        int? GetCibilScore(int customerId);
        int GetAppliedLoans(int customerId);
        int GetCustomerApprovedLoans(int customerId);
        decimal GetCustomerDisbursedAmount(int customerId);
        decimal GetEligibleLoanAmount(int customerId);
    }
}