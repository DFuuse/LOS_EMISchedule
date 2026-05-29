using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class InterestAccrual
    {
        [Key]
        public int AccrualId { get; set; }

        [Required]
        [ForeignKey("LoanAccount")]
        public int LoanAccountId { get; set; }
        public LoanAccount LoanAccount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InterestAmount { get; set; }
    }
}
