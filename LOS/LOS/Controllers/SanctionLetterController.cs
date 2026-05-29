using LOS.Interfaces;
using LOS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.ConstrainedExecution;
using System.Security.Claims;

namespace LOS.Controllers
{
    public class SanctionLetterController : Controller
    {
        public ISanctionLetterService service;
        private IWebHostEnvironment env;
        public SanctionLetterController(ISanctionLetterService service, IWebHostEnvironment env)
        {
            this.service = service;
            this.env = env;
        }
        public IActionResult Index(DateTime? fromDate, DateTime? toDate, string filterType, string status)
        {
            var data = service.GetAllSanctions();

            var result = new List<SanctionLetter>();

            foreach (var item in data)
            {
                bool condition = true;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    if (item.CreatedAt.Date < fromDate.Value.Date ||
                        item.CreatedAt.Date > toDate.Value.Date)
                    {
                        condition = false;
                    }
                }

                if (filterType == "weekly")
                {
                    DateTime lastWeek = DateTime.Now.AddDays(-7);

                    if (item.CreatedAt < lastWeek)
                    {
                        condition = false;
                    }
                }

                if (filterType == "monthly")
                {
                    DateTime lastMonth = DateTime.Now.AddMonths(-1);

                    if (item.CreatedAt < lastMonth)
                    {
                        condition = false;
                    }
                }

                if (status == "pending")
                {
                    if (item.LoanDeals.Disbursement != null)
                    {
                        condition = false;
                    }
                }

                if (status == "disbursed")
                {
                    if (item.LoanDeals.Disbursement == null)
                    {
                        condition = false;
                    }
                }

                if (condition)
                {
                    result.Add(item);
                }
            }

            return View(result);
        }

        public IActionResult AddSanction()
        {
            ViewBag.Customers = service.GetValidCustomers();
            return View();
        }
        [HttpPost]
        public IActionResult LoadDetails(SanctionLetter s)
        {
            ViewBag.Customers = service.GetValidCustomers();
            var data = service.GetLoanDetails(s.LoanDealId);
            ModelState.Clear();
            return View("AddSanction", data);
        }

        [HttpPost]
        public IActionResult AddSanction(SanctionLetter s)
        {
            string path = service.GeneratePDF(s);

            s.FilePath = path;
            s.CreatedAt = DateTime.Now;
            s.CreatedBy = User.FindFirst(ClaimTypes.Email)?.Value ?? ""; 
            service.AddSanction(s);

            var customerEmail = service.GetCustomerEmail(s.LoanDealId);
            string physicalPath = Path.Combine(env.WebRootPath, path.TrimStart('/'));
            service.SendSanctionEmail(customerEmail,physicalPath);

            return RedirectToAction("Index");
        }

    }
}