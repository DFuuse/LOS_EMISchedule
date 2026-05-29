using LOS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace LOS.Controllers
{
    [Authorize(Roles = "Officer")]
    public class OfficerController : Controller
    {
        private ILoanDealService loanService;
        private IKycService kycService;
        private IDashboardService dashboardService;

        public OfficerController(ILoanDealService loanService, IKycService kycService, IDashboardService dashboardService)
        {
            this.loanService = loanService;
            this.kycService = kycService;
            this.dashboardService = dashboardService;
        }

        public IActionResult Dashboard()
        {
            ViewBag.RejectedLoans = dashboardService.GetRejectedLoans();
            ViewBag.DisbursedLoans = dashboardService.GetDisbursedLoans();
            ViewBag.TotalCustomers = dashboardService.GetTotalCustomers();
            ViewBag.EligibleCustomers = dashboardService.GetEligibleCustomers();
            ViewBag.PendingLoanReviews = dashboardService.GetPendingLoanReviews();
            ViewBag.ApprovedLoans = dashboardService.GetApprovedLoans();
            ViewBag.TotalDisbursedAmount = dashboardService.GetTotalDisbursedAmount();

            return View();
        }

        public IActionResult LoanApplications(string? status)
        {
            var data = loanService.GetLoansForOfficer(status);
            ViewBag.SelectedStatus = status;
            return View(data);
        }

        public IActionResult ReviewLoan(int id)
        {
            loanService.ChangeStatus(id);
            var data = loanService.GetLoanDetailsForOfficer(id);
            if (data == null)
            {
                return RedirectToAction("LoanApplications");
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult ApproveLoan(int loanDealId)
        {
            int officerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            loanService.ApproveLoan(loanDealId, officerId);
            TempData["SuccessMessage"] = "Loan application approved successfully.";
            return RedirectToAction("LoanApplications");
        }

        [HttpPost]
        public IActionResult RejectLoan(int loanDealId, string rejectionReason)
        {
            int officerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            loanService.RejectLoan(loanDealId, officerId, rejectionReason);
            TempData["SuccessMessage"] = "Loan application rejected successfully.";
            return RedirectToAction("LoanApplications");
        }

        public IActionResult KycReviews(string? dateFilter)
        {
            var data = kycService.GetKycReviewList(dateFilter);
            ViewBag.SelectedDateFilter = dateFilter;
            return View(data);
        }

        public IActionResult KycDetails(int customerId)
        {
            var data = kycService.GetKycDetails(customerId);

            if (data == null)
            {
                return RedirectToAction("KycReviews");
            }

            ViewBag.IsKycApproved = kycService.IsKycFullyApproved(customerId);
            ViewBag.IsCibilGenerated = kycService.IsCibilGenerated(customerId);
            ViewBag.IsCibilOutdated = kycService.IsCibilOutdated(customerId);
            ViewBag.IsEligible = kycService.IsEligible(customerId);
            ViewBag.IsScoreCardGenerated = kycService.IsScoreCardGenerated(customerId);
            ViewBag.CibilReport = kycService.GetCibilReport(customerId);
            ViewBag.EligibilityResult = kycService.GetEligibilityResult(customerId);
            ViewBag.ScoreCard = kycService.GetScoreCard(customerId);

            return View(data);
        }

        [HttpPost]
        public IActionResult ApproveSelectedKycDocuments(int customerId, string[] documentTypes)
        {
            bool data = kycService.UpdateSelectedKycDocuments(customerId, documentTypes, "Approved", out string message, null);

            if (data)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["InfoMessage"] = message;
            }
            return RedirectToAction("KycDetails", new { customerId = customerId });
        }

        [HttpPost]
        public IActionResult RejectSelectedKycDocuments(int customerId, string[] documentTypes, string rejectionReason)
        {
            bool data = kycService.UpdateSelectedKycDocuments(customerId, documentTypes, "Rejected", out string message, rejectionReason);

            if (data)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["InfoMessage"] = message;
            }
            return RedirectToAction("KycDetails", new { customerId = customerId });
        }
    }
}