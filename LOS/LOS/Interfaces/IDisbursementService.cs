using LOS.Models;

namespace LOS.Interfaces
{
    public interface IDisbursementService
    {
        void AddDisbursement(Disbursement d);
        public void SendMail(int loanDealId);
    }
}