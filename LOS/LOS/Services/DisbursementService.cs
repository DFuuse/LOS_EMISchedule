using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;

namespace LOS.Services
{
    public class DisbursementService : IDisbursementService
    {
        public ApplicationDbContext db;
        public DisbursementService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public void AddDisbursement(Disbursement d)
        {
            d.DisbursementStatus =d.DisbursementDate.Date <= DateTime.Now.Date? "Disbursed": "Pending";
            db.Disbursements.Add(d);
            db.SaveChanges();
        }

        public void SendMail(int loanDealId)
        {
            var data = db.LoanDeals.Include(x => x.Customer).Include(x => x.Disbursement).FirstOrDefault(x => x.LoanDealId == loanDealId);

            if (data == null)
                return;

            string name = data.Customer.FirstName+ " "+data.Customer.LastName;
            string email =data.Customer.Email;

            MailMessage mail =new MailMessage();

            mail.From =new MailAddress("madaleaniket50@gmail.com");
            mail.To.Add(email);
            mail.Subject ="Loan Disbursement Notification";
            mail.Body =
            $@"Dear {name},

            Your loan has been processed.

            Loan Deal Id :
            {data.LoanDealId}

            Disbursed Amount :
            ₹{data.Disbursement.DisbursedAmount}

            Disbursement Date :
            {data.Disbursement.DisbursementDate:dd MMM yyyy}

            Thank You.

            LOS Team";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.Port = 587;
            smtp.Credentials =new NetworkCredential("madaleaniket50@gmail.com","uocrykfjoninxejx");
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
    }
}