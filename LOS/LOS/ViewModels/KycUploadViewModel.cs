using Microsoft.AspNetCore.Http;

namespace LOS.ViewModels
{
    public class KycUploadViewModel
    {
        public string? DocumentType { get; set; }

        public IFormFile? DocumentFile { get; set; }

        public List<string> AvailableDocumentTypes { get; set; } = new();

        public List<KycDocumentStatusViewModel> ExistingDocuments { get; set; } = new();
    }
}