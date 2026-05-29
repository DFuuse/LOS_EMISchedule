using LOS.Models;
using LOS.ViewModels;

namespace LOS.Interfaces
{
    public interface IKycService
    {
        KycUploadViewModel GetUploadPageData(int customerId, string? documentType);

        bool UploadDocument(int customerId, KycUploadViewModel model, string webRootPath, out string message);

        List<OfficerKycListItemViewModel> GetKycReviewList(string? dateFilter);

        OfficerKycDetailsViewModel? GetKycDetails(int customerId);

        bool UpdateSelectedKycDocuments(int customerId, string[] documentTypes, string status, out string message, string? rejectionReason);

        bool IsKycFullyApproved(int customerId);

        bool IsCibilGenerated(int customerId);

        bool IsCibilOutdated(int customerId);

        bool IsEligible(int customerId);

        bool IsScoreCardGenerated(int customerId);

        CibilReport? GetCibilReport(int customerId);

        EligibilityResult? GetEligibilityResult(int customerId);

        ScoreCard? GetScoreCard(int customerId);
    }
}