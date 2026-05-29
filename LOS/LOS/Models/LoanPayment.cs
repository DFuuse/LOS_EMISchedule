using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanPayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("LoanAccount")]
        public int LoanAccountId { get; set; }
        public LoanAccount LoanAccount { get; set; }

        [Required]
        [ForeignKey("EMISchedule")]
        public int? EMIScheduleId { get; set; }
        public EMISchedule? EMISchedule { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PenaltyAmount { get; set; }

        public string PaymentType { get; set; }

        [Required]
        public string PaymentMode { get; set; }

        [Required]
        [StringLength(100)]
        public string TransactionReference { get; set; }

        [Required]
        public string PaymentStatus { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
