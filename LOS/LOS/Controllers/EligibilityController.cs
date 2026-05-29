using LOS.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    [Authorize(Roles = "Officer")]
    public class EligibilityController : Controller
    {
        private readonly IEligibilityService service;

        public EligibilityController(IEligibilityService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult CheckEligibility(int customerId)
        {
            var eligibility = service.GenerateEligibilityFromCibil(customerId);
            if (eligibility == null)
            {
                TempData["InfoMessage"] = "CIBIL report is not generated yet.";
                return RedirectToAction("KycDetails", "Officer", new { customerId });
            }
            return View(eligibility);
        }

        [HttpPost]
        public IActionResult Approve(int eligibilityId)
        {
            service.UpdateEligibility(eligibilityId, true, null);
            int customerId = service.GetCustomerIdByEligibilityId(eligibilityId);
            TempData["SuccessMessage"] = "Customer marked as eligible.";
            return RedirectToAction("KycDetails", "Officer", new { customerId = customerId });
        }

        [HttpPost]
        public IActionResult Reject(int eligibilityId, string rejectionReason)
        {
            service.UpdateEligibility(eligibilityId, false, rejectionReason);
            int customerId = service.GetCustomerIdByEligibilityId(eligibilityId);
            TempData["SuccessMessage"] = "Customer marked as not eligible.";
            return RedirectToAction("KycDetails", "Officer", new { customerId = customerId });
        }
    }
}