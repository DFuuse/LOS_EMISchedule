using System.Security.Claims;
using LOS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    [Authorize]
    public class CibilController : Controller
    {
        private ICibilService service;

        public CibilController(ICibilService service)
        {
            this.service = service;
        }

        [Authorize(Roles = "Officer")]
        public IActionResult Generate(int customerId)
        {
            string officerName = User.Identity?.Name ?? "Officer";
            bool data = service.GenerateCibilReport(customerId, officerName, out string message);

            if (data)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["InfoMessage"] = message;
            }
            return RedirectToAction("KycDetails", "Officer", new { customerId = customerId });
        }

        [Authorize(Roles = "Customer")]
        public IActionResult MyCibil()
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = service.GetCibilByCustomerId(customerId);

            if (data == null)
            {
                ViewBag.Message = "CIBIL report not generated yet.";
                return View();
            }
            return View(data);
        }
    }
}