using iTextSharp.text;
using iTextSharp.text.pdf;
using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace LOS.Services
{
    public class SanctionLetterService : ISanctionLetterService
    {
        public ApplicationDbContext db;
        public SanctionLetterService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public List<SelectListItem> GetValidCustomers()
        {
            var customers = db.LoanDeals.Include(x => x.Customer).Include(x => x.DealReviews)
                .Where(x =>x.DealReviews.ReviewStatus == "Approved" && !db.SanctionLetters
                .Any(s => s.LoanDealId == x.LoanDealId))
                .Select(x => new SelectListItem
                {
                    Value = x.LoanDealId.ToString(),
                    Text = x.Customer.FirstName + " " + x.Customer.LastName
                })
                .ToList();

            return customers;
        }

        public SanctionLetter GetLoanDetails(int loanDealId)
        {
            var data = db.LoanDeals
                .Include(x => x.LoanType)
                .Include(x => x.DealReviews)
                .Where(x =>x.LoanDealId == loanDealId && x.DealReviews.ReviewStatus == "Approved")
                .Select(x => new SanctionLetter
                {
                    LoanDealId = x.LoanDealId,
                    LoanAmount = x.RequestedAmount,
                    InterestRate = x.InterestRate,
                    TenureMonths = x.TenureMonths,
                    EMIAmount=x.EMIAmount
                })
                .FirstOrDefault();

            return data;
        }

        public string GeneratePDF(SanctionLetter s)
        {
            var data = db.LoanDeals.Include(x => x.Customer).Include(x => x.LoanType).FirstOrDefault(x => x.LoanDealId == s.LoanDealId);

            string customerName =data.Customer.FirstName + " " +data.Customer.LastName;

            string loanType =data.LoanType.LoanTypeName;

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","SanctionLetters");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName ="Sanction_" + s.LoanDealId + ".pdf";

            string fullPath =Path.Combine(folderPath, fileName);

            iTextSharp.text.Document doc = new iTextSharp.text.Document(PageSize.A4);

            PdfWriter.GetInstance(doc,new FileStream(fullPath, FileMode.Create));

            doc.Open();

            iTextSharp.text.Font heading =FontFactory.GetFont(FontFactory.HELVETICA_BOLD,18);

            iTextSharp.text.Font normal =FontFactory.GetFont(FontFactory.HELVETICA,12);

            Paragraph title =new Paragraph("Loan Sanction Letter",heading);

            title.Alignment = Element.ALIGN_CENTER;

            doc.Add(title);

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("Date: " + DateTime.Now.ToString("dd MMM yyyy"),normal));

            doc.Add(new Paragraph("Sanction Letter No: SL-2026-00" + s.LoanDealId,normal));

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("To,",normal));

            doc.Add(new Paragraph(customerName,normal));

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("Subject: Loan Sanction Approval", heading));

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph("Dear Sir/Madam,", normal));

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph(
                "We are pleased to inform you that your loan application has been approved based on the documents and verification completed by our bank.",
                normal));

            doc.Add(new Paragraph(" "));

            PdfPTable table = new PdfPTable(2);

            table.WidthPercentage = 100;

            table.AddCell("Loan Type");
            table.AddCell(loanType);

            table.AddCell("Sanctioned Amount");
            table.AddCell("₹ " + s.LoanAmount);

            table.AddCell("Interest Rate");
            table.AddCell(s.InterestRate + "% per annum");

            table.AddCell("Loan Tenure");
            table.AddCell(s.TenureMonths + " Months");

            table.AddCell("EMI Amount");
            table.AddCell("₹ " + s.EMIAmount);

            table.AddCell("Disbursement Mode");
            table.AddCell("Bank Transfer");

            doc.Add(table);

            doc.Add(new Paragraph(" "));

            Paragraph termsHeading =new Paragraph("Terms and Conditions:",heading);

            doc.Add(termsHeading);

            doc.Add(new Paragraph(
                "1. The borrower must pay EMI on or before the due date every month.",normal));

            doc.Add(new Paragraph(
                "2. Delay in payment may attract penalty charges.",normal));

            doc.Add(new Paragraph(
                "3. The loan amount will be disbursed after completion of all required formalities.",normal));

            doc.Add(new Paragraph(
                "4. The bank reserves the right to cancel the sanction in case of incorrect information.",normal));

            doc.Add(new Paragraph(" "));

            doc.Add(new Paragraph(
                "Please sign and return a copy of this letter as acceptance of the loan terms and conditions.",
                normal));

            doc.Close();

            return "/SanctionLetters/" + fileName;
        }

        public void AddSanction(SanctionLetter s)
        {
            db.SanctionLetters.Add(s);
            db.SaveChanges();
        }

        public List<SanctionLetter> GetAllSanctions()
        {
            var data = db.SanctionLetters
                .Include(x => x.LoanDeals)
                .ThenInclude(x => x.Customer)
                .Include(x => x.LoanDeals)
                .ThenInclude(x => x.Disbursement)
                .ToList();

            foreach (var item in data)
            {
                var dis = item.LoanDeals.Disbursement;

                if (dis != null)
                {
                    if (DateTime.Now.Date >= dis.DisbursementDate.Date)
                    {
                        dis.DisbursementStatus = "Disbursed";
                    }
                    else
                    {
                        dis.DisbursementStatus = "Pending";
                    }

                    db.Disbursements.Update(dis);
                }
            }

            db.SaveChanges();
            return data;
        }
        public string GetCustomerEmail(int loanDealId)
        {
            return db.LoanDeals.Where(x => x.LoanDealId == loanDealId).Select(x => x.Customer.Email).FirstOrDefault();
        }

        public void SendSanctionEmail(string toEmail, string filePath)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("madaleaniket50@gmail.com");
            mail.To.Add(toEmail);
            mail.Subject = "Loan Sanction Letter";
            mail.Body = "Dear Customer,\n\nPlease find attached your loan sanction letter.\n\nRegards,\nLOS Team";

            Attachment attachment = new Attachment(filePath);
            mail.Attachments.Add(attachment);

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.Port = 587;
            smtp.Credentials = new NetworkCredential("madaleaniket50@gmail.com", "uocrykfjoninxejx");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
    }
}