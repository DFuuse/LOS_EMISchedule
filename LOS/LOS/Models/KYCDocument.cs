using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class KYCDocument
    {
        [Key]
        public int DocumentId { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? AadhaarFilePath { get; set; }
        public string? AadhaarOriginalFileName { get; set; }
        public string AadhaarVerificationStatus { get; set; } = "Not Uploaded";
        public DateTime? AadhaarUploadedOn { get; set; }
        public string? AadhaarRejectionReason { get; set; }

        public string? PanFilePath { get; set; }
        public string? PanOriginalFileName { get; set; }
        public string PanVerificationStatus { get; set; } = "Not Uploaded";
        public DateTime? PanUploadedOn { get; set; }
        public string? PanRejectionReason { get; set; }

        public string? SalarySlipFilePath { get; set; }
        public string? SalarySlipOriginalFileName { get; set; }
        public string SalarySlipVerificationStatus { get; set; } = "Not Uploaded";
        public DateTime? SalarySlipUploadedOn { get; set; }
        public string? SalarySlipRejectionReason { get; set; }
    }
}
