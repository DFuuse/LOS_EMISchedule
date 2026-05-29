using LOS.Data;
using LOS.Interface;
using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Service
{
    public class EligibilityService : IEligibilityService
    {
        private ApplicationDbContext db;

        public EligibilityService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public EligibilityResult? GetEligibilityByCustomerId(int customerId)
        {
            return db.EligibilityResults.Include(x => x.Customer).FirstOrDefault(x => x.CustomerId == customerId);
        }

        public EligibilityResult GenerateEligibilityFromCibil(int customerId)
        {
            var cibil = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);
            if (cibil == null)
            {
                return null;
            }

            var eligibility = db.EligibilityResults.Include(x => x.Customer).FirstOrDefault(x => x.CustomerId == customerId);

            if (eligibility != null && (eligibility.ReviewStatus == "Eligible" || eligibility.ReviewStatus == "Not Eligible"))
            {
                return eligibility;
            }

            if (eligibility == null)
            {
                eligibility = new EligibilityResult
                {
                    CustomerId = customerId
                };

                db.EligibilityResults.Add(eligibility);
            }

            eligibility.CibilScore = cibil.CibilScore;

            if (cibil.CibilScore >= 750)
            {
                eligibility.IsEligible = true;
                eligibility.ReviewStatus = "Eligible";
                eligibility.RejectionReason = null;
            }
            else if (cibil.CibilScore >= 650 && cibil.CibilScore <= 749)
            {
                eligibility.IsEligible = null;
                eligibility.ReviewStatus = "Pending";
                eligibility.RejectionReason = null;
            }
            else
            {
                eligibility.IsEligible = false;
                eligibility.ReviewStatus = "Not Eligible";
                eligibility.RejectionReason = "Low CIBIL score.";
            }

            db.SaveChanges();

            return db.EligibilityResults.Include(x => x.Customer).First(x => x.CustomerId == customerId);
        }

        public void UpdateEligibility(int eligibilityId, bool isEligible, string? rejectionReason)
        {
            var eligibility = db.EligibilityResults.FirstOrDefault(x => x.EligibilityId == eligibilityId);

            if (eligibility != null)
            {
                eligibility.IsEligible = isEligible;

                if (isEligible)
                {
                    eligibility.ReviewStatus = "Eligible";
                    eligibility.RejectionReason = null;
                }
                else
                {
                    eligibility.ReviewStatus = "Not Eligible";
                    eligibility.RejectionReason = rejectionReason;
                }

                db.SaveChanges();
            }
        }

        public int GetCustomerIdByEligibilityId(int eligibilityId)
        {
            return db.EligibilityResults.Where(x => x.EligibilityId == eligibilityId)
                .Select(x => x.CustomerId).FirstOrDefault();
        }
    }
}