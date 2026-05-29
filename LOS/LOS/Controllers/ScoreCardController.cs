using System.Security.Claims;
using LOS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    [Authorize]
    public class ScoreCardController : Controller
    {
        private readonly IScoreCardService service;

        public ScoreCardController(IScoreCardService service)
        {
            this.service = service;
        }

        [Authorize(Roles = "Officer")]
        public IActionResult Generate(int customerId)
        {
            string officerName = User.Identity?.Name ?? "Officer";
            bool result = service.GenerateScoreCard(customerId, officerName, out string message);

            if (result)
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
        public IActionResult MyScoreCard()
        {
            int customerId = Convert.ToInt32( User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var scoreCard = service.GetScoreCardByCustomerId(customerId);

            if (scoreCard == null)
            {
                ViewBag.Message = "ScoreCard is not generated yet.";
                return View();
            }

            return View(scoreCard);
        }
    }
}