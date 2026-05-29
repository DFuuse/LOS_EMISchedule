using LOS.Interfaces;
using LOS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LOS.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private ICustomerService customerService;
        private ITrackStatusService trackStatusService;
        private IDashboardService dashboardService;


        public CustomerController(ICustomerService customerService, ITrackStatusService trackStatusService, IDashboardService dashboardService)
        {
            this.customerService = customerService;
            this.trackStatusService = trackStatusService;
            this.dashboardService = dashboardService;
        }

        public IActionResult Dashboard()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            ViewBag.EligibilityStatus = dashboardService.GetEligibilityStatus(customerId);
            ViewBag.CibilScore = dashboardService.GetCibilScore(customerId);
            ViewBag.AppliedLoans = dashboardService.GetAppliedLoans(customerId);
            ViewBag.ApprovedLoans = dashboardService.GetCustomerApprovedLoans(customerId);
            ViewBag.DisbursedAmount = dashboardService.GetCustomerDisbursedAmount(customerId);
            ViewBag.EligibleLoanAmount = dashboardService.GetEligibleLoanAmount(customerId);

            return View();
        }

        public IActionResult Profile()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = customerService.GetCustomerById(customerId);
            if (data == null)
            {
                return RedirectToAction("Dashboard");
            }
            return View(data);
        }

        public IActionResult EditProfile()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = customerService.GetCustomerById(customerId);
            if (data == null)
            {
                return RedirectToAction("Dashboard");
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult EditProfile(Customer customer)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            customer.CustomerId = customerId;

            ModelState.Remove("Password");
            ModelState.Remove("Role");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("KYCDocument");
            ModelState.Remove("CibilReport");
            ModelState.Remove("ScoreCard");
            ModelState.Remove("EligibilityResult");
            ModelState.Remove("LoanDeals");

            if (customerService.EmailExistsForOtherCustomer(customer.Email, customerId))
            {
                ModelState.AddModelError("Email", "This email address is already registered.");
                return View(customer);
            }

            if (customerService.UserNameExistsForOtherCustomer(customer.UserName, customerId))
            {
                ModelState.AddModelError("UserName", "This username is already taken.");
                return View(customer);
            }

            if (!string.IsNullOrWhiteSpace(customer.PAN) && customerService.PanExistsForOtherCustomer(customer.PAN, customerId))
            {
                ModelState.AddModelError("PAN", "This PAN number is already registered.");
                return View(customer);
            }

            if (!string.IsNullOrWhiteSpace(customer.AadhaarNo) && customerService.AadhaarExistsForOtherCustomer(customer.AadhaarNo, customerId))
            {
                ModelState.AddModelError("AadhaarNo", "This Aadhaar number is already registered.");
                return View(customer);
            }

            if (ModelState.IsValid)
            {
                customerService.UpdateCustomerProfile(customer);
                TempData["SuccessMessage"] = "Profile updated successfully.";
                return RedirectToAction("Profile");
            }
            return View(customer);
        }

        public IActionResult TrackStatus()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = trackStatusService.GetCustomerTrackStatus(customerId);
            return View(data);
        }
    }
}
