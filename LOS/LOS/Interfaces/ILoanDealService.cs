using LOS.Models;

namespace LOS.Interfaces
{
    public interface ILoanDealService
    {
        List<LoanType> GetLoanTypes();
        bool CanCustomerApply(int customerId);
        bool IsAmountAllowed(int customerId, decimal requestedAmount);
        void ApplyLoan(LoanDeals loanDeal);
        List<LoanDeals> GetCustomerLoans(int customerId);
        List<LoanDeals> GetLoansForOfficer(string? status);
        LoanDeals? GetLoanById(int loanDealId);
        bool CanEditLoan(int loanDealId, int customerId);
        void UpdateLoan(LoanDeals loanDeal);
        bool CanDeleteLoan(int loanDealId, int customerId);
        void DeleteLoan(int loanDealId);
        LoanDeals? GetLoanDetailsForOfficer(int loanDealId);
        void ChangeStatus(int loanDealId);
        void ApproveLoan(int loanDealId, int officerId);
        void RejectLoan(int loanDealId, int officerId, string rejectionReason);
        decimal GetEligibleLoanAmount(int customerId);
        decimal GetInterestRate(int loanTypeId);
        decimal CalculateEMI(decimal amount, decimal InterestRate, int tenureMonths);
    }
}
