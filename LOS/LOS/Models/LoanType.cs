using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanType
    {
        [Key]
        public int LoanTypeId { get; set; }

        [Required(ErrorMessage = "Loan type name is required.")]
        public string LoanTypeName { get; set; }

        [Required(ErrorMessage = "Interest rate is required.")]
        [Range(1, 50, ErrorMessage = "Interest rate must be between 1 and 50.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; }  

        public List<LoanDeals>? LoanDeals { get; set; }
    }
}