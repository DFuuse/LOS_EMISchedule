using System.Security.Claims;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    [Authorize(Roles = "Customer")]
    public class LoanController : Controller
    {
        private readonly ILoanDealService service;

        public LoanController(ILoanDealService service)
        {
            this.service = service;
        }

        public IActionResult Apply()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (!service.CanCustomerApply(customerId))
            {
                ViewBag.Error = "You cannot apply for a loan because your eligibility/score card is pending or you already have a pending/approved loan application.";
                return View();
            }
            ViewBag.LoanTypes = service.GetLoanTypes();
            var data = service.GetEligibleLoanAmount(customerId);
            ViewBag.EligibleLoanAmount = data;
            return View();
        }

        [HttpPost]
        public IActionResult Apply(LoanDeals loanDeal)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            ViewBag.LoanTypes = service.GetLoanTypes();
            ViewBag.EligibleLoanAmount = service.GetEligibleLoanAmount(customerId);

            if (!service.IsAmountAllowed(customerId, loanDeal.RequestedAmount))
            {
                ModelState.AddModelError("RequestedAmount", "Requested amount exceeds eligible amount");
                return View(loanDeal);
            }

            loanDeal.InterestRate = service.GetInterestRate(loanDeal.LoanTypeId);
            loanDeal.EMIAmount = service.CalculateEMI(loanDeal.RequestedAmount,loanDeal.InterestRate,loanDeal.TenureMonths);
            loanDeal.CustomerId = customerId;

            if (ModelState.IsValid)
            {
                service.ApplyLoan(loanDeal);
                TempData["SuccessMessage"] = "Loan application submitted successfully.";
                return RedirectToAction("MyLoans");
            }
            ViewBag.LoanTypes = service.GetLoanTypes();
            return View(loanDeal);
        }

        public IActionResult MyLoans()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = service.GetCustomerLoans(customerId);
            return View(data);
        }

        public IActionResult EditLoans(int id)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (!service.CanEditLoan(id, customerId))
            {
                TempData["InfoMessage"] = "This application is already reviewed. You cannot edit it."; 
                return RedirectToAction("MyLoans");
            }

            var data = service.GetLoanById(id);  
            ViewBag.LoanTypes = service.GetLoanTypes();
            ViewBag.EligibleLoanAmount = service.GetEligibleLoanAmount(customerId);
            return View(data);
        }

        [HttpPost]
        public IActionResult EditLoans(LoanDeals loanDeal)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            ViewBag.LoanTypes = service.GetLoanTypes();
            ViewBag.EligibleLoanAmount = service.GetEligibleLoanAmount(customerId);

            if (!service.IsAmountAllowed(customerId, loanDeal.RequestedAmount))
            {
                ModelState.AddModelError("RequestedAmount", "Requested amount exceeds eligible amount");
                ViewBag.LoanTypes = service.GetLoanTypes();
                return View(loanDeal);
            }

            loanDeal.CustomerId = customerId;
            loanDeal.InterestRate = service.GetInterestRate(loanDeal.LoanTypeId);
            loanDeal.EMIAmount = service.CalculateEMI(loanDeal.RequestedAmount,loanDeal.InterestRate,loanDeal.TenureMonths);
            
            if (ModelState.IsValid)
            {
                service.UpdateLoan(loanDeal);
                TempData["SuccessMessage"] = "Loan application updated successfully.";
                return RedirectToAction("MyLoans");
            }
            return View(loanDeal);
        }

        public IActionResult Delete(int id)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (!service.CanDeleteLoan(id, customerId))
            {
                TempData["InfoMessage"] = "Approved application cannot be deleted.";
                return RedirectToAction("MyLoans");
            }
            service.DeleteLoan(id);
            TempData["SuccessMessage"] = "Loan application deleted successfully.";
            return RedirectToAction("MyLoans");
        }
    }
}