using System.ComponentModel.DataAnnotations;

namespace LOS.Models
{
    public class RegistrationOtp
    {
        [Key]
        public int OtpId { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string OtpCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime ExpiryTime { get; set; }

        public bool IsUsed { get; set; } = false;
    }
}