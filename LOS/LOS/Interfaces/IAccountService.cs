using LOS.Models;
using LOS.ViewModels;

namespace LOS.Services
{
    public interface IAccountService
    {
        Customer? ValidateLogin(LoginViewModel model);

        bool EmailExists(string email);

        bool UserNameExists(string username);

        Customer CreateCustomer(RegisterViewModel model);

        Customer? GetCustomerById(int id);

        Customer? GetCustomerByEmail(string email);

        void SaveCustomer(Customer customer);

        void UpdatePassword(string email, string newPassword);

        string GenerateOtp();

        bool PanExists(string pan);
        bool AadhaarExists(string aadhaar);

        void SaveOtp(string email, string otp);
        bool VerifyOtp(string email, string otp);
    }
}