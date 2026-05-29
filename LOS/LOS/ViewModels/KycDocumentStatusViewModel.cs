namespace LOS.ViewModels
{
    public class KycDocumentStatusViewModel
    {
        public int DocumentId { get; set; }
        public int CustomerId { get; set; }

        public string DocumentType { get; set; } = string.Empty;

        public string? FilePath { get; set; }

        public string? OriginalFileName { get; set; }

        public string VerificationStatus { get; set; } = "Not Uploaded";

        public DateTime? UploadedOn { get; set; }
        public string? RejectionReason { get; set; }
    }
}