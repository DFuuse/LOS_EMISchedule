using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class PenaltyCharge
    {
        [Key]
        public int PenaltyId { get; set; }

        [Required]
        [ForeignKey("LoanAccount")]
        public int LoanAccountId { get; set; }
        public LoanAccount LoanAccount { get; set; }

        [Required]
        [ForeignKey("EMISchedule")]
        public int EMIScheduleId { get; set; }
        public EMISchedule EMISchedule { get; set; }

        [Required]
        [StringLength(50)]
        public string PenaltyType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PenaltyAmount { get; set; }

        [Required]
        [StringLength(30)]
        public string PenaltyStatus { get; set; }
    }
}
