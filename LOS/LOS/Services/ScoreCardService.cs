using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Services
{
    public class ScoreCardService : IScoreCardService
    {
        private ApplicationDbContext db;

        public ScoreCardService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public ScoreCard? GetScoreCardByCustomerId(int customerId)
        {
            return db.ScoreCards.Include(x => x.Customer).ThenInclude(x => x.CibilReport).FirstOrDefault(x => x.CustomerId == customerId);
        }

        public bool GenerateScoreCard(int customerId, string officerName, out string message)
        {
            var customer = db.Customers.Include(x => x.CibilReport).Include(x => x.EligibilityResult).FirstOrDefault(x => x.CustomerId == customerId);

            if (customer == null)
            {
                message = "Customer not found.";
                return false;
            }

            if (customer.CibilReport == null)
            {
                message = "CIBIL report is not generated yet.";
                return false;
            }

            if (customer.EligibilityResult == null || customer.EligibilityResult.IsEligible != true)
            {
                message = "Customer is not eligible. ScoreCard cannot be generated.";
                return false;
            }

            decimal eligibleAmount = CalculateEligibleLoanAmount(customer);
            string riskCategory = CalculateRiskCategory(customer.CibilReport.CibilScore, eligibleAmount);

            var existing = db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);

            if (existing == null)
            {
                var scoreCard = new ScoreCard
                {
                    CustomerId = customerId,
                    EligibleLoanAmount = eligibleAmount,
                    RiskCategory = riskCategory,
                    CreatedBy = officerName,
                    CreatedAt = DateTime.Now
                };

                db.ScoreCards.Add(scoreCard);
                db.SaveChanges();
                message = "ScoreCard generated successfully.";
                return true;
            }

            existing.EligibleLoanAmount = eligibleAmount;
            existing.RiskCategory = riskCategory;
            existing.ModifiedBy = officerName;
            existing.ModifiedAt = DateTime.Now;

            db.SaveChanges();
            message = "ScoreCard updated successfully.";
            return true;
        }

        private decimal CalculateEligibleLoanAmount(Customer customer)
        {
            decimal salary = customer.MonthlyIncome ?? 0;
            int cibil = customer.CibilReport?.CibilScore ?? 0;

            if (salary > 100000)
            {
                if (cibil >= 800)
                {
                    return 5000000;
                }
                else if (cibil >= 750)
                {
                    return 4000000;
                }
                else if (cibil >= 650)
                {
                    return 2500000;
                }
                else
                {
                    return 0;
                }
            }
            else if (salary >= 90000)
            {
                if (cibil >= 800)
                {
                    return 4000000;
                }
                else if (cibil >= 750)
                {
                    return 3000000;
                }
                else if (cibil >= 650)
                {
                    return 2000000;
                }
                else
                {
                    return 0;
                }
            }
            else if (salary >= 70000)
            {
                if (cibil >= 800)
                {
                    return 2500000;
                }
                else if (cibil >= 750)
                {
                    return 2000000;
                }
                else if (cibil >= 650)
                {
                    return 1000000;
                }
                else
                {
                    return 0;
                }
            }
            else if (salary >= 50000)
            {
                if (cibil >= 750)
                {
                    return 1000000;
                }
                else if (cibil >= 650)
                {
                    return 500000;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }     
        }

        private string CalculateRiskCategory(int cibil, decimal eligibleAmount)
        {
            if (cibil >= 800 && eligibleAmount >= 5000000)
            {
                return "Low Risk";
            }
            else if (cibil >= 750 && eligibleAmount >= 2500000)
            {
                return "Medium Risk";
            }
            else if (cibil >= 650 && eligibleAmount > 0)
            {
                return "High Risk";
            }
            else
            {
                return "None";
            }           
        }
    }
}