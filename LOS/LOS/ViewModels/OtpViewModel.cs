using System.ComponentModel.DataAnnotations;

namespace LOS.ViewModels
{
    public class OtpViewModel
    {
        [Required(ErrorMessage = "OTP is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must be a 6 digit number.")]
        [Display(Name = "One Time Password")]
        public string Otp { get; set; } = string.Empty;
    }
}
