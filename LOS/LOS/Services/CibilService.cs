using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Services
{
    public class CibilService : ICibilService
    {
        private readonly ApplicationDbContext db;
        private readonly IKycService service;

        public CibilService(ApplicationDbContext db, IKycService service)
        {
            this.db = db;
            this.service = service;
        }

        public CibilReport? GetCibilByCustomerId(int customerId)
        {
            return db.CibilReports.Include(x => x.Customer).FirstOrDefault(x => x.CustomerId == customerId);
        }

        public bool GenerateCibilReport(int customerId, string officerName, out string message)
        {
            if (!service.IsKycFullyApproved(customerId))
            {
                message = "CIBIL cannot be generated because KYC is not fully approved.";
                return false;
            }

            var customer = db.Customers.FirstOrDefault(x => x.CustomerId == customerId);

            if (customer == null)
            {
                message = "Customer not found.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(customer.PAN))
            {
                message = "Customer PAN number is missing.";
                return false;
            }

            int score = CalculateCibilScore(customer);

            var existing = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);

            if (existing == null)
            {
                var report = new CibilReport
                {
                    CustomerId = customer.CustomerId,
                    PAN = customer.PAN,
                    CibilScore = score,
                    CheckDate = DateTime.Now,
                    CreatedAt = DateTime.Now,
                    CreatedBy = officerName
                };

                db.CibilReports.Add(report);
                db.SaveChanges();

                message = "CIBIL report generated successfully.";
                return true;
            }

            existing.PAN = customer.PAN;
            existing.CibilScore = score;
            existing.CheckDate = DateTime.Now;
            existing.ModifiedAt = DateTime.Now;
            existing.ModifiedBy = officerName;

            db.SaveChanges();

            message = "CIBIL report updated successfully.";
            return true;
        }

        private int CalculateCibilScore(Customer customer)
        {
            int score = 400;

            if (customer.MonthlyIncome > 100000)
            {
                score += 300;
            }
            else if (customer.MonthlyIncome > 50000)
            {
                score += 200;
            }

            if (customer.ExistingEMI == null || customer.ExistingEMI < 10000)
            {
                score += 100;
            }

            if (customer.EmploymentType == "Salaried")
            {
                score += 100;
            }

            if (score > 900)
            {
                score = 900;
            }

            return score;
        }
    }
}