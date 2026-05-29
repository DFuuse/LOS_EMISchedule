using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class DealReviews
    {
        [Key]
        public int ReviewId { get; set; }

        [ForeignKey("LoanDeals")]
        public int LoanDealId { get; set; }
        public LoanDeals? LoanDeals { get; set; }

        [ForeignKey("Officer")]
        public int? OfficerId { get; set; }
        public Customer? Officer { get; set; }

        [Required]
        public string ReviewStatus { get; set; } = "Pending";

        public string? RejectionReason { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.Now;
    }
}
