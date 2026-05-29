using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanClosure
    {
        [Key]
        public int LoanClosureId { get; set; }

        [Required]
        [ForeignKey("LoanAccount")]
        public int LoanAccountId { get; set; }
        public LoanAccount LoanAccount { get; set; }

        [Required]
        public string ClosureType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalSettlementAmount { get; set; }

        [Required]
        public string ClosureStatus { get; set; }
        
    }
}
