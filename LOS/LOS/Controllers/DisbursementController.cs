using LOS.Interfaces;
using LOS.Models;
using Microsoft.AspNetCore.Mvc;

namespace LOS.Controllers
{
    public class DisbursementController : Controller
    {
        public IDisbursementService service;
        public DisbursementController(IDisbursementService service)
        {
            this.service = service;
        }
        [HttpPost]
        public IActionResult Disburse(Disbursement model)
        {
            if (ModelState.IsValid)
            {
                service.AddDisbursement(model);
                service.SendMail(model.LoanDealId);
            }
            return RedirectToAction("Index", "SanctionLetter");
        }
    }
}