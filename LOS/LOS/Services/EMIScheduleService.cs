using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace LOS.Services
{
    public class EMIScheduleService : IEMISchedule
    {
        ApplicationDbContext db;
        IEmailSender emailSender;

        public EMIScheduleService(ApplicationDbContext db, IEmailSender emailSender)
        {
            this.db = db;
            this.emailSender = emailSender;
            
        }
        public List<EMISchedule> FetchEmiUser(int customerId)
        {
            var data = db.EMISchedules
                    .Include(e => e.LoanAccount)
                    .ThenInclude(la => la.LoanDeal)
                    .ThenInclude(ld => ld.LoanType)
                    .Where(e => e.LoanAccount.CustomerId == customerId)
                    .OrderBy(e => e.InstallmentNo)
                    .ToList();

            return data;
        }

        public void GenerateEMISchedule(int loanAccountId)
        {
            var loan = db.LoanAccounts
                .Include(l => l.LoanDeal)
                    .ThenInclude(d => d.Customer)
                .Include(l => l.LoanDeal)
                    .ThenInclude(d => d.Disbursement)
                .FirstOrDefault(l => l.LoanAccountId == loanAccountId);

            if (loan == null ||
                loan.LoanStatus == "Closed" ||
                loan.RemainingTenureMonths <= 0 ||
                loan.LoanDeal.Disbursement == null)
            {
                return;
            }

            var lastEmi = db.EMISchedules
                .Where(e => e.LoanAccountId == loanAccountId)
                .OrderByDescending(e => e.InstallmentNo)
                .FirstOrDefault();

            decimal monthlyRate = loan.LoanDeal.InterestRate / 12 / 100;

            decimal openingBalance = loan.OutstandingPrincipal;

            decimal interestAmount = Math.Round(
                openingBalance * monthlyRate, 2);

            decimal principalAmount = Math.Round(
                loan.LoanDeal.EMIAmount - interestAmount, 2);

            principalAmount = Math.Min(principalAmount, openingBalance);

            decimal closingBalance = Math.Round(
                openingBalance - principalAmount, 2);

            var emi = new EMISchedule
            {
                LoanAccountId = loan.LoanAccountId,
                InstallmentNo = loan.GeneratedInstallments + 1,
                DueDate = GetNextDueDate(loan),

                EMIAmount = loan.LoanDeal.EMIAmount,
                OpeningBalance = openingBalance,
                InterestAmount = interestAmount,
                PrincipalAmount = principalAmount,
                ClosingBalance = closingBalance,

                EMIStatus = "Pending",
                CreatedDate = DateTime.Now
            };

            db.EMISchedules.Add(emi);

            loan.GeneratedInstallments++;

            db.SaveChanges();

            SendEMIReminder(
                loan.LoanDeal.Customer.FirstName,
                loan.LoanDeal.Customer.Email,
                emi.EMIAmount,
                emi.DueDate
            );
        }

        public DateTime GetNextDueDate(LoanAccount loan)
        {
            var lastEmi = db.EMISchedules
                .Where(e => e.LoanAccountId == loan.LoanAccountId)
                .OrderByDescending(e => e.InstallmentNo)
                .FirstOrDefault();

            if (lastEmi != null)
            {
                return lastEmi.DueDate.AddMonths(1);
            }

            DateTime disbursementDate =
                loan.LoanDeal.Disbursement.DisbursementDate;

            int preferredDay =
                loan.LoanDeal.PrefferedDate;

            DateTime firstDueDate = new DateTime(
                disbursementDate.Year,
                disbursementDate.Month,
                1)
                .AddMonths(1);

            return new DateTime(
                firstDueDate.Year,
                firstDueDate.Month,
                preferredDay);
        }

        public void SendEMIReminder( string customerName, string toEmail,decimal emiAmount,DateTime dueDate)
        {
        string subject = "EMI Payment Reminder";

        string body = $@"
        Dear {customerName},

        Your EMI has been generated.

        EMI Amount : ₹{emiAmount:N2}
        Due Date   : {dueDate:dd-MMM-yyyy}

        Please ensure timely payment to avoid penalties.

        Regards,
        LOS Team";

        emailSender.SendEmail(toEmail, subject, body);
        }

        public void GeneratePendingEMIs()
        {
            var loans = db.LoanAccounts
                .Where(l => l.LoanStatus == "Active")
                .ToList();

            foreach (var loan in loans)
            {
                GenerateEMISchedule(loan.LoanAccountId);

            }
        }

        public List<EMISchedule> EMICollection()
        {
            var data = db.EMISchedules
                            .Include(e => e.LoanAccount)
                            .ThenInclude(l => l.Customer)
                            .Include(e => e.LoanAccount)
                            .ThenInclude(l => l.LoanDeal)
                            .Include(f=>f.LoanPayments)
                            .Where(e => e.EMIStatus == "Paid")
                            .OrderBy(e => e.InstallmentNo)
                            .ToList();

            return data;
        }

        public List<EMISchedule> PendingPayment()
        {
            var data = db.EMISchedules
                            .Include(e => e.LoanAccount)
                            .ThenInclude(l => l.Customer)
                            .Include(e => e.LoanAccount)
                            .ThenInclude(l => l.LoanDeal)
                            
                            .Where(e => e.EMIStatus == "Pending")
                            .OrderBy(e => e.InstallmentNo)
                            .ToList();

            return data;
        }

        //public void UpdateLoanTable(int loanAccId)
        //{
        //    var emi = db.EMISchedules
        //        .Include(e => e.LoanAccount)
        //        .Where(e => e.LoanAccountId == loanAccId &&
        //                    e.EMIStatus == "Paid")
        //        .OrderByDescending(e => e.InstallmentNo)
        //        .FirstOrDefault();

        //    if (emi == null)
        //        return;

        //    emi.LoanAccount.OutstandingPrincipal = emi.ClosingBalance;

        //    emi.LoanAccount.RemainingTenureMonths--;

        //    if (emi.LoanAccount.OutstandingPrincipal <= 0 ||
        //        emi.LoanAccount.RemainingTenureMonths <= 0)
        //    {
        //        emi.LoanAccount.OutstandingPrincipal = 0;
        //        emi.LoanAccount.LoanStatus = "Closed";
        //    }

        //    db.SaveChanges();
    }
    }

