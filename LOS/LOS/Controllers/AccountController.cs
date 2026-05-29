using LOS.Interfaces;
using LOS.Models;
using LOS.Services;
using LOS.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Principal;
using System.Text.Json;

namespace LOS.Controllers
{
    public class AccountController : Controller
    {
        private const string RegistrationDataKey = "PendingRegistration";

        //private const string LoginCustomerIdKey = "PendingLoginCustomerId";
        //private const string LoginRememberKey = "PendingLoginRemember";
        //private const string LoginOtpKey = "LoginOtp";

        private const string ResetEmailKey = "ResetEmail";
        private const string ResetOtpKey = "ResetOtp";

        private readonly IAccountService service;
        private readonly IEmailSender emailSender;
        private readonly IJwtService jwtService;

        public AccountController(IAccountService service, IEmailSender emailSender, IJwtService jwtService)
        {
            this.service = service;
            this.emailSender = emailSender;
            this.jwtService = jwtService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Officer"))
                {
                    return RedirectToAction("Dashboard", "Officer");
                }      
                else if (User.IsInRole("Customer"))
                {
                    return RedirectToAction("Dashboard", "Customer");
                }               
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = service.ValidateLogin(model);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username/email or password.");
                return View(model);
            }

            if (user.Role == "Officer")
            {
                SignIn(user, model.RememberMe);
                return RedirectToAction("Dashboard", "Officer");
            }

            SignIn(user, model.RememberMe);

            return RedirectToAction("Dashboard", "Customer");

            //string otp = service.GenerateOtp();

            //HttpContext.Session.SetInt32(LoginCustomerIdKey, user.CustomerId);
            //HttpContext.Session.SetString(LoginRememberKey, model.RememberMe.ToString());
            //HttpContext.Session.SetString(LoginOtpKey, otp);

            //emailSender.SendOtp(user.Email, otp, "login");
            //TempData["InfoMessage"] = "OTP sent to your registered email address.";
            //return RedirectToAction("VerifyLoginOtp");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
                
            if (model.DateOfBirth.HasValue && model.DateOfBirth.Value.Date > DateTime.Today.AddYears(-18))
            {
                ModelState.AddModelError("DateOfBirth", "Customer must be at least 18 years old.");
                return View(model);
            }

            if (service.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "This email address is already registered.");
                return View(model);
            }

            if (service.UserNameExists(model.UserName))
            {
                ModelState.AddModelError("UserName", "This username is already taken.");
                return View(model);
            }

            if (service.PanExists(model.PAN))
            {
                ModelState.AddModelError("PAN", "This PAN number is already registered.");
                return View(model);
            }

            if (service.AadhaarExists(model.AadhaarNo))
            {
                ModelState.AddModelError("AadhaarNo", "This Aadhaar number is already registered.");
                return View(model);
            }

            string otp = service.GenerateOtp();

            HttpContext.Session.SetString(RegistrationDataKey, JsonSerializer.Serialize(model));
            service.SaveOtp(model.Email, otp);

            emailSender.SendOtp(model.Email, otp, "customer registration");
            TempData["InfoMessage"] = "OTP sent to your email address.";
            return RedirectToAction("VerifyRegistrationOtp");
        }

        [HttpGet]
        public IActionResult VerifyRegistrationOtp()
        {
            if (HttpContext.Session.GetString(RegistrationDataKey) == null)
            {
                return RedirectToAction("Register");
            }          
            return View(new OtpViewModel());
        }

        [HttpPost]
        public IActionResult VerifyRegistrationOtp(OtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? registrationData = HttpContext.Session.GetString(RegistrationDataKey);

            if (string.IsNullOrEmpty(registrationData))
            {
                return RedirectToAction("Register");
            }

            var registration = JsonSerializer.Deserialize<RegisterViewModel>(registrationData);

            if (registration == null)
            {
                return RedirectToAction("Register");
            }

            bool isValidOtp = service.VerifyOtp(registration.Email, model.Otp);

            if (!isValidOtp)
            {
                ModelState.AddModelError("Otp", "Invalid or expired OTP.");
                return View(model);
            }

            var customer = service.CreateCustomer(registration);
            service.SaveCustomer(customer);

            HttpContext.Session.Remove(RegistrationDataKey);

            TempData["SuccessMessage"] = "Registration completed successfully. Please sign in.";
            return RedirectToAction("Login");
        }

        //[HttpGet]
        //public IActionResult VerifyLoginOtp()
        //{
        //    if (HttpContext.Session.GetInt32(LoginCustomerIdKey) == null)
        //    {
        //        return RedirectToAction("Login");
        //    }
        //    return View(new OtpViewModel());
        //}

        //[HttpPost]
        //public IActionResult VerifyLoginOtp(OtpViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    int? customerId = HttpContext.Session.GetInt32(LoginCustomerIdKey);
        //    string? storedOtp = HttpContext.Session.GetString(LoginOtpKey);

        //    if (customerId == null || storedOtp != model.Otp)
        //    {
        //        ModelState.AddModelError("Otp", "Invalid OTP.");
        //        return View(model);
        //    }

        //    var customer = service.GetCustomerById(customerId.Value);

        //    if (customer == null)
        //    {
        //        return RedirectToAction("Login");
        //    }
               
        //    bool rememberMe = bool.TryParse(HttpContext.Session.GetString(LoginRememberKey), out bool remember) && remember;

        //    SignIn(customer, rememberMe);

        //    HttpContext.Session.Remove(LoginCustomerIdKey);
        //    HttpContext.Session.Remove(LoginRememberKey);
        //    HttpContext.Session.Remove(LoginOtpKey);

        //    return RedirectToAction("Dashboard", "Customer");
        //}

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customer = service.GetCustomerByEmail(model.Email);

            if (customer == null)
            {
                ModelState.AddModelError("Email", "No customer account found with this email address.");
                return View(model);
            }

            string otp = service.GenerateOtp();

            HttpContext.Session.SetString(ResetEmailKey, model.Email);
            HttpContext.Session.SetString(ResetOtpKey, otp);

            emailSender.SendOtp(model.Email, otp, "password reset");
            TempData["InfoMessage"] = "Password reset OTP sent to your email address.";
            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (HttpContext.Session.GetString(ResetEmailKey) == null)
            {
                return RedirectToAction("ForgotPassword");
            }
            return View(new ResetPasswordViewModel());
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? email = HttpContext.Session.GetString(ResetEmailKey);
            string? storedOtp = HttpContext.Session.GetString(ResetOtpKey);

            if (email == null || storedOtp != model.Otp)
            {
                ModelState.AddModelError("Otp", "Invalid OTP.");
                return View(model);
            }

            service.UpdatePassword(email, model.NewPassword);

            HttpContext.Session.Remove(ResetEmailKey);
            HttpContext.Session.Remove(ResetOtpKey);

            TempData["SuccessMessage"] = "Password reset successfully. Please sign in.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
            Response.Cookies.Delete("jwtToken");
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private void SignIn(Customer customer, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                 new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()),
                 new Claim(ClaimTypes.Name, customer.FirstName + " " + customer.LastName),
                 new Claim(ClaimTypes.Email, customer.Email),
                 new Claim(ClaimTypes.Role, customer.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddHours(2)
            };

            HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties
            ).Wait();

            string token = jwtService.GenerateToken(customer);

            Response.Cookies.Append("jwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = rememberMe
                    ? DateTime.Now.AddDays(7)
                    : DateTime.Now.AddHours(2)
            });
        }
    }
}