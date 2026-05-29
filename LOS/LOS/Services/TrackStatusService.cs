using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using LOS.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LOS.Services
{
    public class TrackStatusService : ITrackStatusService
    {
        private ApplicationDbContext db;

        public TrackStatusService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public List<TrackStatusViewModel> GetCustomerTrackStatus(int customerId)
        {
            var status = new List<TrackStatusViewModel>();

            var kyc = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);
            var cibil = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);
            var eligibility = db.EligibilityResults.FirstOrDefault(x => x.CustomerId == customerId);
            var scoreCard = db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);
            var loan = db.LoanDeals.Include(x => x.DealReviews).Include(x => x.Disbursement).Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.LoanDealId).FirstOrDefault();

            bool kycApproved =kyc != null && kyc.AadhaarVerificationStatus == "Approved" && 
            kyc.PanVerificationStatus == "Approved" && kyc.SalarySlipVerificationStatus == "Approved";

            bool kycRejected =kyc != null && (kyc.AadhaarVerificationStatus == "Rejected" ||
            kyc.PanVerificationStatus == "Rejected" || kyc.SalarySlipVerificationStatus == "Rejected");

            var kycStatus = new TrackStatusViewModel
            {
                Title = "KYC Verification",
                Status = "Pending",
                Message = "Your KYC verification is pending."
            };

            if (kycApproved)
            {
                kycStatus.Status = "Approved";
                kycStatus.IsCompleted = true;
                kycStatus.Message = "Your KYC documents are approved.";
            }
            else if (kycRejected)
            {
                kycStatus.Status = "Rejected";
                kycStatus.IsRejected = true;
                string reason=" ";
                if (kyc.AadhaarVerificationStatus == "Rejected")
                {
                    reason += $"Aadhar: {kyc.AadhaarRejectionReason}";
                }

                if (kyc.PanVerificationStatus == "Rejected")
                {
                    reason += $"PAN: {kyc.PanRejectionReason}";
                }

                if (kyc.SalarySlipVerificationStatus == "Rejected")
                {
                    reason += $"Salary Slip: {kyc.SalarySlipRejectionReason}";
                }
                kycStatus.Message = $"Your KYC documents are rejected. {reason}";
            }
            status.Add(kycStatus);

            var cibilStatus = new TrackStatusViewModel
            {
                Title = "CIBIL Report",
                Status = "Pending",
                Message = "Your CIBIL report is not generated yet."
            };

            if (cibil != null)
            {
                cibilStatus.Status = "Generated";
                cibilStatus.IsCompleted = true;
                cibilStatus.Message = $"Your CIBIL score is {cibil.CibilScore}.";
            }
            status.Add(cibilStatus);

            var eligibilityStatus = new TrackStatusViewModel
            {
                Title = "Eligibility Check",
                Status = "Pending",
                Message = "Eligibility is not checked yet."
            };

            if (eligibility != null)
            {
                eligibilityStatus.Status = eligibility.ReviewStatus;

                if (eligibility.IsEligible == true)
                {
                    eligibilityStatus.IsCompleted = true;
                    eligibilityStatus.Message = "You are eligible for loan.";
                }
                else
                {
                    eligibilityStatus.IsRejected = true;
                    eligibilityStatus.Message =$"You are not eligible for loan. Reason: {eligibility.RejectionReason}";
                }
            }
            status.Add(eligibilityStatus);

            var scoreCardStatus = new TrackStatusViewModel
            {
                Title = "ScoreCard",
                Status = "Pending",
                Message = "ScoreCard is not generated yet."
            };

            if (scoreCard != null)
            {
                scoreCardStatus.Status = "Generated";
                scoreCardStatus.IsCompleted = true;
                scoreCardStatus.Message =$"Eligible loan amount: ₹{scoreCard.EligibleLoanAmount}";
            }
            status.Add(scoreCardStatus);

            var loanStatus = new TrackStatusViewModel
            {
                Title = "Loan Application Review",
                Status = "Not Applied",
                Message = "You have not applied for loan."
            };

            if (loan != null)
            {
                loanStatus.Status = loan.DealReviews?.ReviewStatus;

                if (loanStatus.Status == "Approved")
                {
                    loanStatus.IsCompleted = true;
                    loanStatus.Message = "Loan application approved.";
                }
                else if (loanStatus.Status == "Rejected")
                {
                    loanStatus.IsRejected = true;
                    loanStatus.Message = $"Loan application rejected. Reason: {loan.DealReviews.RejectionReason}";
                }
                else
                {
                    loanStatus.Message = "Loan application is under review.";
                }
            }
            status.Add(loanStatus);

            var disbursementStatus = new TrackStatusViewModel
            {
                Title = "Disbursement",
                Status = "Pending",
                Message = "Loan amount not disbursed yet."
            };

            if (loan?.Disbursement != null)
            {
                disbursementStatus.Status =loan.Disbursement.DisbursementStatus;
                disbursementStatus.Message =$"Disbursement Date: {loan.Disbursement.DisbursementDate}\n Disbursement status: {loan.Disbursement.DisbursementStatus}";

                if (loan.Disbursement.DisbursementStatus == "Disbursed")
                {
                    disbursementStatus.IsCompleted = true;
                }
            }
            status.Add(disbursementStatus);

            return status;
        }
    }
}