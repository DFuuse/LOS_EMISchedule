using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z]+$",
        ErrorMessage = "Only alphabets are allowed")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z]+$",
        ErrorMessage = "Only alphabets are allowed")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [RegularExpression(@"^[A-Za-z][A-Za-z0-9._%+-]*@gmail\.com$",
            ErrorMessage = "Enter valid Gmail address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Username must be between 4 and 30 characters.")]
        public string UserName { get; set; } = string.Empty;

        [RegularExpression(@"^[7-9]\d{9}$",
            ErrorMessage = "Mobile number must be a valid 10 digit Indian mobile number.")]
        [StringLength(10, MinimumLength = 10,
            ErrorMessage = "Mobile number must be exactly 10 digits.")]
        public string? Mobile { get; set; }

        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$",
            ErrorMessage = "PAN number must be in valid format. Example: ABCDE1234F")]
        [StringLength(10, MinimumLength = 10,
            ErrorMessage = "PAN number must be exactly 10 characters.")]
        public string? PAN { get; set; }

        [RegularExpression(@"^[2-9]{1}[0-9]{11}$",
            ErrorMessage = "Aadhaar number must be 12 digits and should not start with 0 or 1.")]
        [StringLength(12, MinimumLength = 12,
            ErrorMessage = "Aadhaar number must be exactly 12 digits.")]
        public string? AadhaarNo { get; set; }

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string? Address { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string? Gender { get; set; }
        public string? EmploymentType { get; set; }

        [Range(1, 999999999, ErrorMessage = "Monthly income must be greater than 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MonthlyIncome { get; set; }

        [Range(0, 999999999, ErrorMessage = "Existing EMI cannot be negative.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ExistingEMI { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and contain uppercase letter, lowercase letter, number, and special character."
        )]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } = "Customer";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ModifiedAt { get; set; }

        public List<KYCDocument>? KYCDocument { get; set; }
        public CibilReport? CibilReport { get; set; }
        public ScoreCard? ScoreCard { get; set; }
        public EligibilityResult? EligibilityResult { get; set; }
        public List<LoanDeals>? LoanDeals { get; set; }
        public List<LoanAccount>? LoanAccounts { get; set; }
        public List<Ticket>? Tickets { get; set; }
    }
}
