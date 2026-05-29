using LOS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LOS.Interfaces
{
    public interface ISanctionLetterService
    {

        public List<SelectListItem> GetValidCustomers();
        public SanctionLetter GetLoanDetails(int loanDealId);

        string GeneratePDF(SanctionLetter s);

        void AddSanction(SanctionLetter s);
        public List<SanctionLetter> GetAllSanctions();
        public string GetCustomerEmail(int loanDealId);
        public void SendSanctionEmail(string toEmail, string filePath);
    }
}