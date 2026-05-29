using LOS.Models;

namespace LOS.ViewModels
{
    public class OfficerKycDetailsViewModel
    {
        public Customer Customer { get; set; } = new();

        public List<KycDocumentStatusViewModel> Documents { get; set; } = new();
    }
}