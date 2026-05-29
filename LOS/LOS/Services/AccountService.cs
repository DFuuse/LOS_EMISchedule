using LOS.Data;
using LOS.Models;
using LOS.ViewModels;

namespace LOS.Services
{
    public class AccountService : IAccountService
    {
        private ApplicationDbContext db;

        public AccountService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public Customer? ValidateLogin(LoginViewModel model)
        {
            return db.Customers.FirstOrDefault(x =>(x.Email == model.UserNameOrEmail || x.UserName == model.UserNameOrEmail) && x.Password == model.Password);
        }

        public bool EmailExists(string email)
        {
            return db.Customers.Any(x => x.Email == email);
        }

        public bool UserNameExists(string username)
        {
            return db.Customers.Any(x => x.UserName == username);
        }

        public bool PanExists(string pan)
        {
            return db.Customers.Any(x => x.PAN == pan);
        }

        public bool AadhaarExists(string aadhaar)
        {
            return db.Customers.Any(x => x.AadhaarNo == aadhaar);
        }

        public Customer CreateCustomer(RegisterViewModel model)
        {
            return new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                Email = model.Email,
                Mobile = model.Mobile,
                Address = model.Address,
                AadhaarNo = model.AadhaarNo,
                PAN = model.PAN.ToUpper(),
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                EmploymentType = model.EmploymentType,
                MonthlyIncome = model.MonthlyIncome,
                ExistingEMI = model.ExistingEMI,
                Password = model.Password,
                Role = "Customer"
            };
        }

        public Customer? GetCustomerById(int id)
        {
            return db.Customers.Find(id);
        }

        public Customer? GetCustomerByEmail(string email)
        {
            return db.Customers.FirstOrDefault(x => x.Email == email);
        }

        public void SaveCustomer(Customer customer)
        {
            db.Customers.Add(customer);
            db.SaveChanges();
        }

        public void UpdatePassword(string email, string newPassword)
        {
            var customer = db.Customers.FirstOrDefault(x => x.Email == email);

            if (customer != null)
            {
                customer.Password = newPassword;
                db.SaveChanges();
            }
        }

        public string GenerateOtp()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }

        public void SaveOtp(string email, string otp)
        {
            var oldOtps = db.RegistrationOtps.Where(x => x.Email == email).ToList();
            db.RegistrationOtps.RemoveRange(oldOtps);

            var newOtp = new RegistrationOtp
            {
                Email = email,
                OtpCode = otp,
                CreatedAt = DateTime.Now,
                ExpiryTime = DateTime.Now.AddMinutes(5),
                IsUsed = false
            };
            db.RegistrationOtps.Add(newOtp);
            db.SaveChanges();
        }

        public bool VerifyOtp(string email, string otp)
        {
            var data = db.RegistrationOtps.FirstOrDefault(x =>x.Email == email && x.OtpCode == otp && x.IsUsed == false);
            if (data == null)
            {
                return false;
            }

            if (data.ExpiryTime < DateTime.Now)
            {
                db.RegistrationOtps.Remove(data);
                db.SaveChanges();
                return false;
            }

            data.IsUsed = true;
            db.RegistrationOtps.Remove(data);
            db.SaveChanges();

            return true;
        }
    }
}