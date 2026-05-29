using System.Security.Claims;
using LOS.Interfaces;
using LOS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    [Authorize(Roles = "Customer")]
    public class KycController : Controller
    {
        private readonly IKycService service;
        private readonly IWebHostEnvironment environment;

        public KycController(IKycService service, IWebHostEnvironment environment)
        {
            this.service = service;
            this.environment = environment;
        }

        [HttpGet]
        public IActionResult Upload(string? documentType)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var data = service.GetUploadPageData(customerId, documentType);
            return View(data);
        }

        [HttpPost]
        public IActionResult Upload(KycUploadViewModel model)
        {
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            bool result = service.UploadDocument(customerId, model, environment.WebRootPath, out string message);

            if (!result)
            {
                TempData["InfoMessage"] = message;
                var data = service.GetUploadPageData(customerId, model.DocumentType);
                data.DocumentFile = model.DocumentFile;
                return View(data);
            }
            TempData["SuccessMessage"] = message;
            return RedirectToAction("Upload");
        }
    }
}