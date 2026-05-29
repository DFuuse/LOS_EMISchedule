using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class ForeclosureRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        [ForeignKey("LoanAccount")]
        public int LoanAccountId { get; set; }
        public LoanAccount LoanAccount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SettlementAmount { get; set; }

        [Required]
        public string RequestStatus { get; set; }

        public int? ApprovedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
