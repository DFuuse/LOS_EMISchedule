using System.ComponentModel.DataAnnotations;

namespace LOS.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First name is required.")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z]+$",
        ErrorMessage = "Only alphabets are allowed")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z]+$",
        ErrorMessage = "Only alphabets are allowed")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Username must be between 4 and 30 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "Username can contain letters, numbers, dot, underscore, and hyphen only.")]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [RegularExpression(@"^[A-Za-z][A-Za-z0-9._%+-]*@gmail\.com$",
            ErrorMessage = "Enter valid Gmail address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^[7-9]\d{9}$", ErrorMessage = "Phone number must be a valid 10 digit Indian mobile number.")]
        [Display(Name = "Phone Number")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250, MinimumLength = 10, ErrorMessage = "Address must be between 10 and 250 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aadhaar card number is required.")]
        [RegularExpression(@"^[2-9]{1}[0-9]{11}$", ErrorMessage = "Aadhaar number is invalid.")]
        [Display(Name = "Aadhaar Card Number")]
        public string AadhaarNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "PAN card number is required.")]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "PAN number must be in valid format.")]
        [Display(Name = "PAN Card Number")]
        public string PAN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Employment type is required.")]
        [Display(Name = "Employment Type")]
        public string EmploymentType { get; set; } = string.Empty;

        [Range(1, 999999999, ErrorMessage = "Monthly income must be greater than 0.")]
        [Display(Name = "Monthly Income")]
        public decimal? MonthlyIncome { get; set; }

        [Range(0, 999999999, ErrorMessage = "Existing EMI cannot be negative.")]
        [Display(Name = "Existing EMI")]
        public decimal? ExistingEMI { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and contain uppercase letter, lowercase letter, number, and special character.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Password and confirm password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
