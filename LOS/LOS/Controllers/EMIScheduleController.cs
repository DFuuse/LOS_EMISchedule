using LOS.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LOS.Controllers
{
    public class EMIScheduleController : Controller
    {
        IEMISchedule schedule;

        public EMIScheduleController(IEMISchedule schedule)
        {
            this.schedule = schedule;
        }

        public IActionResult UserEMISchedules()
        {
            //int customerId = 2;
            int customerId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var d = schedule.FetchEmiUser(customerId);
            return View(d);
        }

        public IActionResult EmiCollection()
        {
            var d = schedule.EMICollection();
            return View(d);
        }

        public IActionResult PendingPayment()
        {
            var d = schedule.PendingPayment();
            return View(d);
        }

        
    }
}
