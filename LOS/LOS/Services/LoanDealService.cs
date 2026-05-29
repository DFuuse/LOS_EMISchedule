using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Services
{
    public class LoanDealService : ILoanDealService
    {
        private ApplicationDbContext db;

        public LoanDealService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public List<LoanType> GetLoanTypes()
        {
            var data = db.LoanTypes.ToList();
            return data;
        }

        public bool CanCustomerApply(int customerId)
        {
            var eligibility = db.EligibilityResults.FirstOrDefault(x => x.CustomerId == customerId);

            if (eligibility==null)
            {
                return false;
            }

            if (eligibility.IsEligible == false || eligibility.ReviewStatus == "Not Eligible")
            {
                return false;
            }

            var scoreCard = db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);

            if (scoreCard == null)
            {
                return false;
            }
            var activeLoan = db.LoanDeals.Include(x => x.DealReviews).FirstOrDefault(x =>
            x.CustomerId == customerId && (x.CurrentStatus == "Pending" || x.DealReviews.ReviewStatus == "Pending" 
            || x.DealReviews.ReviewStatus == "Approved"));
            if (activeLoan != null)
            {
                return false;
            }
            return true;
        }

        public bool IsAmountAllowed(int customerId, decimal requestedAmount)
        {
            var scoreCard = db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);

            if (scoreCard == null)
            {
                return false;
            }

            if (requestedAmount > scoreCard.EligibleLoanAmount)
            {
                return false;
            }
            return true;
        }

        public void ApplyLoan(LoanDeals loanDeal)
        {
            loanDeal.CurrentStatus = "Pending";
            loanDeal.CreatedAt = DateTime.Now;
            db.LoanDeals.Add(loanDeal);
            db.SaveChanges();

            var review = new DealReviews
            {
                LoanDealId = loanDeal.LoanDealId,
                OfficerId = null,
                ReviewStatus = "Pending"
            };

            db.DealReviews.Add(review);
            db.SaveChanges();
        }

        public List<LoanDeals> GetCustomerLoans(int customerId)
        {
            var data = db.LoanDeals.Include(x => x.LoanType).Include(x => x.DealReviews).Where(x => x.CustomerId == customerId)
                .ToList();
            return data;
        }

        public LoanDeals? GetLoanById(int loanDealId)
        {
            var data= db.LoanDeals.Include(x => x.LoanType).Include(x => x.DealReviews).FirstOrDefault(x => x.LoanDealId == loanDealId);
            return data;
        }

        public bool CanEditLoan(int loanDealId, int customerId)
        {
            var data = db.LoanDeals.Include(x => x.DealReviews).FirstOrDefault(x => x.LoanDealId == loanDealId && x.CustomerId == customerId);

            if (data.CurrentStatus != "Pending")
            {
                return false;
            }

            if (data.DealReviews.ReviewStatus != "Pending")
            {
                return false;
            }
            return true;
        }

        public void UpdateLoan(LoanDeals loanDeal)
        {
            var existingLoan = db.LoanDeals.Find(loanDeal.LoanDealId);
            existingLoan.LoanTypeId = loanDeal.LoanTypeId;
            existingLoan.RequestedAmount = loanDeal.RequestedAmount;
            existingLoan.TenureMonths = loanDeal.TenureMonths;
            existingLoan.InterestRate = loanDeal.InterestRate;
            existingLoan.EMIAmount = loanDeal.EMIAmount;
            existingLoan.ModifyAt = DateTime.Now;
            db.SaveChanges();
        }

        public bool CanDeleteLoan(int loanDealId, int customerId)
        {
            var data = db.LoanDeals.Include(x => x.DealReviews).FirstOrDefault(x => x.LoanDealId == loanDealId &&x.CustomerId == customerId);

            if (data.CurrentStatus == "Pending")
            {
                return true;
            }

            if (data.CurrentStatus == "Reviewed" && data.DealReviews.ReviewStatus == "Rejected")
            {
                return true;
            }
            return false;
        }

        public void DeleteLoan(int loanDealId)
        {
            var data = db.LoanDeals.Find(loanDealId);
            db.LoanDeals.Remove(data);
            db.SaveChanges();
        }

        public List<LoanDeals> GetLoansForOfficer(string? status)
        {
            var data = db.LoanDeals.Include(x => x.Customer).Include(x => x.LoanType).Include(x => x.DealReviews).ToList();

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Pending")
                {
                    data = data.Where(x => x.CurrentStatus == "Pending").ToList();
                }
                else if (status == "Reviewed")
                {
                    data = data.Where(x => x.CurrentStatus == "Reviewed").ToList();
                }
                else if (status == "Approved")
                {
                    data = data.Where(x =>x.DealReviews.ReviewStatus == "Approved").ToList();
                }
                else if (status == "Rejected")
                {
                    data = data.Where(x =>x.DealReviews.ReviewStatus == "Rejected").ToList();
                }
            }
            return data.OrderByDescending(x => x.LoanDealId).ToList();
        }

        public LoanDeals? GetLoanDetailsForOfficer(int loanDealId)
        {
            var data= db.LoanDeals.Include(x => x.Customer).Include(x => x.LoanType).Include(x => x.DealReviews)
                .FirstOrDefault(x => x.LoanDealId == loanDealId);
            return data;
        }

        public void ApproveLoan(int loanDealId, int officerId)
        {
            var data = db.LoanDeals.Include(x => x.DealReviews).FirstOrDefault(x => x.LoanDealId == loanDealId);
            if (data.DealReviews == null)
            {
                data.DealReviews = new DealReviews();
            }

            data.DealReviews.LoanDealId = loanDealId;
            data.DealReviews.OfficerId = officerId;
            data.DealReviews.ReviewStatus = "Approved";
            data.DealReviews.ReviewDate = DateTime.Now;
            db.SaveChanges();
        }

        public void RejectLoan(int loanDealId, int officerId, string rejectionReason)
        {
            var data = db.LoanDeals.Include(x => x.DealReviews).FirstOrDefault(x => x.LoanDealId == loanDealId);
            if (data.DealReviews == null)
            {
                data.DealReviews = new DealReviews();
            }

            data.DealReviews.LoanDealId = loanDealId;
            data.DealReviews.OfficerId = officerId;
            data.DealReviews.ReviewStatus = "Rejected";
            data.DealReviews.ReviewDate = DateTime.Now;
            data.DealReviews.RejectionReason = rejectionReason;
            db.SaveChanges();
        }

        public decimal GetEligibleLoanAmount(int customerId)
        {
            var data=db.ScoreCards.Where(x=>x.CustomerId== customerId).Select(x=>x.EligibleLoanAmount).FirstOrDefault();
            return data;
        }

        public decimal GetInterestRate(int loanTypeId)
        {
            var data= db.LoanTypes.Where(x => x.LoanTypeId == loanTypeId).Select(x => x.InterestRate).FirstOrDefault();
            return data;
        }

        public decimal CalculateEMI(decimal amount, decimal InterestRate, int tenureMonths)
        {
            decimal monthlyRate = InterestRate / 12 / 100;

            double p = Convert.ToDouble(amount);
            double r = Convert.ToDouble(monthlyRate);
            double n = tenureMonths;

            double emi = p * r * Math.Pow(1 + r, n) / (Math.Pow(1 + r, n) - 1);

            return Convert.ToDecimal(Math.Round(emi, 2));
        }

        public void ChangeStatus(int loanDealId)
        {
            var data = db.LoanDeals.FirstOrDefault(x => x.LoanDealId == loanDealId);

            if (data != null && data.CurrentStatus == "Pending")
            {
                data.CurrentStatus = "Reviewed";
                db.SaveChanges();
            }
        }
    }
}