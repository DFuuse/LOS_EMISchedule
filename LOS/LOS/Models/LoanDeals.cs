using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanDeals
    {
        [Key]
        public int LoanDealId { get; set; }

        [ForeignKey("Customer")]
        [Required(ErrorMessage = "Customer id is required.")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [ForeignKey("LoanType")]
        [Required(ErrorMessage = "Loan type is required.")]
        public int LoanTypeId { get; set; }
        public LoanType? LoanType { get; set; }

        [Required(ErrorMessage = "Enter the loan amount.")]
        [Range(1, 999999999, ErrorMessage = "Loan amount must be greater than 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RequestedAmount { get; set; }

        [Required(ErrorMessage ="Please select date.")]
        public int PrefferedDate { get; set; }

        [Required(ErrorMessage = "Enter Bank Account No.")]
        public string BankAccountNo { get; set; }

        [Required(ErrorMessage = "Enter Bank name.")]
        public string BankName { get; set; }

        [Required(ErrorMessage = "Enter IFSC Code.")]
        public string IFSCCode { get; set; }

        [Required(ErrorMessage = "Tenure month is required.")]
        public int TenureMonths { get; set; }

        [Required(ErrorMessage = "Interest Rete is required")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; }

        [Required(ErrorMessage = "EMI amount is required")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal EMIAmount { get; set; }

        [Required]
        public string CurrentStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ModifyAt { get; set; }

        public DealReviews? DealReviews { get; set; }
        public SanctionLetter? SanctionLetter { get; set; }
        public Disbursement? Disbursement { get; set; }
        public LoanAccount? LoanAccount { get; set; }
    }
}