using LOS.Models;

namespace LOS.Interfaces
{
    public interface IEMISchedule
    {
        public List<EMISchedule> FetchEmiUser(int customerId);

        public List<EMISchedule> EMICollection();

        public List<EMISchedule> PendingPayment();
        void GenerateEMISchedule(int loanAccountId);
        void SendEMIReminder(string customerName, string toEmail, decimal emiAmount, DateTime dueDate);
        DateTime GetNextDueDate(LoanAccount loan);
        void GeneratePendingEMIs();

        //void UpdateLoanTable(int loanAccId);
    }
}
