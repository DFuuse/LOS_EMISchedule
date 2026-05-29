using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanAccount
    {
        [Key]
        public int LoanAccountId { get; set; }

        [Required]
        [ForeignKey("LoanDeal")]
        public int LoanDealId { get; set; }
        public LoanDeals LoanDeal { get; set; }

        [Required]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        [Required]
        [StringLength(30)]
        public string LoanAccountNo { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingPrincipal { get; set; }

        public int GeneratedInstallments { get; set; }
        public int RemainingTenureMonths { get; set; }

        [Required]
        public string LoanStatus { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public List<EMISchedule> EMISchedules { get; set; }
        public List<LoanPayment> LoanPayments { get; set; }
        public InterestAccrual InterestAccrual { get; set; }
        public List<PenaltyCharge> PenaltyCharges { get; set; }
        public List<ForeclosureRequest> ForeclosureRequests { get; set; }

        public LoanClosure LoanClosure { get; set; }
    }
}
