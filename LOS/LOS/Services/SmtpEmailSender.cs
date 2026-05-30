using System.Net;
using System.Net.Mail;
using LOS.Interfaces;
using LOS.Models;
using Microsoft.Extensions.Options;

namespace LOS.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailSettings settings;

        public SmtpEmailSender(IOptions<EmailSettings> settings)
        {
            this.settings = settings.Value;
        }

        public void SendOtp(string toEmail, string otp, string purpose)
        {
            string subject = $"LOS OTP for {purpose}";
            string body = BuildOtpMessage(otp, purpose);

            SendEmail(toEmail, subject, body);
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(settings.SmtpHost)
                || string.IsNullOrWhiteSpace(settings.SenderEmail)
                || string.IsNullOrWhiteSpace(settings.UserName)
                || string.IsNullOrWhiteSpace(settings.Password))
            {
                throw new InvalidOperationException(
                    "Email settings are missing. Please configure EmailSettings in appsettings.json."
                );
            }

            using MailMessage message = new MailMessage
            {
                From = new MailAddress(settings.SenderEmail, settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            message.To.Add(toEmail);

            using SmtpClient client = new SmtpClient(settings.SmtpHost, settings.SmtpPort)
            {
                EnableSsl = settings.EnableSsl,
                Credentials = new NetworkCredential(settings.UserName, settings.Password)
            };

            client.Send(message);
        }

        private static string BuildOtpMessage(string otp, string purpose)
        {
            return $@"
            Your LOS OTP for {purpose} is: {otp}

            This OTP is valid for this verification step only.
            If you did not request this OTP, please ignore this email.
               ";
        }

        public void SendEMIReminder(string customerName, string toEmail, decimal emiAmount, DateTime dueDate)
        {
            throw new NotImplementedException();
        }
    }
}