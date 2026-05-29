using LOS.Models;

namespace LOS.Interface
{
    public interface IEligibilityService
    {
        EligibilityResult? GetEligibilityByCustomerId(int customerId);

        EligibilityResult GenerateEligibilityFromCibil(int customerId);

        void UpdateEligibility(int eligibilityId, bool isEligible, string? rejectionReason);

        int GetCustomerIdByEligibilityId(int eligibilityId);
    }
}