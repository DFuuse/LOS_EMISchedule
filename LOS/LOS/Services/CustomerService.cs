using LOS.Data;
using LOS.Interfaces;
using LOS.Models;

namespace LOS.Services
{
    public class CustomerService : ICustomerService
    {
        private ApplicationDbContext db;

        public CustomerService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public Customer? GetCustomerById(int customerId)
        {
            return db.Customers.FirstOrDefault(x => x.CustomerId == customerId);
        }

        public bool EmailExistsForOtherCustomer(string email, int customerId)
        {
            return db.Customers.Any(x => x.Email == email && x.CustomerId != customerId);
        }

        public bool UserNameExistsForOtherCustomer(string username, int customerId)
        {
            return db.Customers.Any(x => x.UserName == username && x.CustomerId != customerId);
        }

        public bool PanExistsForOtherCustomer(string pan, int customerId)
        {
            return db.Customers.Any(x => x.PAN == pan && x.CustomerId != customerId);
        }

        public bool AadhaarExistsForOtherCustomer(string aadhaar, int customerId)
        {
            return db.Customers.Any(x => x.AadhaarNo == aadhaar && x.CustomerId != customerId);
        }

        public void UpdateCustomerProfile(Customer customer)
        {
            var existingCustomer = db.Customers.FirstOrDefault(x => x.CustomerId == customer.CustomerId);

            if (existingCustomer != null)
            {
                existingCustomer.FirstName = customer.FirstName;
                existingCustomer.LastName = customer.LastName;
                existingCustomer.UserName = customer.UserName;
                existingCustomer.Email = customer.Email;
                existingCustomer.Mobile = customer.Mobile;
                existingCustomer.PAN = customer.PAN;
                existingCustomer.AadhaarNo = customer.AadhaarNo;
                existingCustomer.Address = customer.Address;
                existingCustomer.DateOfBirth = customer.DateOfBirth;
                existingCustomer.Gender = customer.Gender;
                existingCustomer.EmploymentType = customer.EmploymentType;
                existingCustomer.MonthlyIncome = customer.MonthlyIncome;
                existingCustomer.ExistingEMI = customer.ExistingEMI;
                existingCustomer.ModifiedAt = DateTime.Now;

                db.SaveChanges();
            }
        }
    }
}