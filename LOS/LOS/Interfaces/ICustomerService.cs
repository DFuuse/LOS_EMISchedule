using LOS.Models;

namespace LOS.Interfaces
{
    public interface ICustomerService
    {
        Customer? GetCustomerById(int customerId);

        void UpdateCustomerProfile(Customer customer);

        bool EmailExistsForOtherCustomer(string email, int customerId);

        bool UserNameExistsForOtherCustomer(string username, int customerId);

        bool PanExistsForOtherCustomer(string pan, int customerId);

        bool AadhaarExistsForOtherCustomer(string aadhaar, int customerId);
    }
}