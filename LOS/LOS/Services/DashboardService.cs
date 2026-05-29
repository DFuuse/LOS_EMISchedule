using LOS.Data;
using LOS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LOS.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext db;

        public DashboardService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public int GetRejectedLoans()
        {
            var data = db.DealReviews.Count(x => x.ReviewStatus == "Rejected");
            return data;
        }

        public int GetDisbursedLoans()
        {
            var data = db.Disbursements.Count();
            return data;
        }

        public int GetTotalCustomers()
        {
            var data = db.Customers.Count(x => x.Role == "Customer");
            return data;
        }

        public int GetEligibleCustomers()
        {
            var data = db.EligibilityResults.Count(x => x.IsEligible == true);
            return data;
        }

        public int GetPendingLoanReviews()
        {
            var data = db.DealReviews.Count(x => x.ReviewStatus == "Pending");
            return data;
        }

        public int GetApprovedLoans()
        {
            var data = db.DealReviews.Count(x => x.ReviewStatus == "Approved");
            return data;
        }

        public decimal GetTotalDisbursedAmount()
        {
            var data = db.Disbursements.Sum(x => (decimal?)x.DisbursedAmount) ?? 0;
            return data;
        }

        public string GetEligibilityStatus(int customerId)
        {
            var eligibility = db.EligibilityResults.FirstOrDefault(x => x.CustomerId == customerId);
            return eligibility?.ReviewStatus ?? "Pending";
        }

        public int? GetCibilScore(int customerId)
        {
            var cibil = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);
            return cibil?.CibilScore;
        }

        public int GetAppliedLoans(int customerId)
        {
            var data = db.LoanDeals.Count(x => x.CustomerId == customerId);
            return data;
        }

        public int GetCustomerApprovedLoans(int customerId)
        {
            var data = db.LoanDeals.Include(x => x.DealReviews)
                .Count(x => x.CustomerId == customerId && x.DealReviews != null && x.DealReviews.ReviewStatus == "Approved");
            return data;
        }

        public decimal GetCustomerDisbursedAmount(int customerId)
        {
            var data = db.LoanDeals.Include(x => x.Disbursement).Where(x => x.CustomerId == customerId && x.Disbursement != null)
                .Sum(x => (decimal?)x.Disbursement.DisbursedAmount) ?? 0;
            return data;
        }

        public decimal GetEligibleLoanAmount(int customerId)
        {
            var scoreCard = db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);
            return scoreCard?.EligibleLoanAmount ?? 0;
        }
    }
}