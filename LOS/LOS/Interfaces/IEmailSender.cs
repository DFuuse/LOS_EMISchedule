namespace LOS.Interfaces
{
    public interface IEmailSender
    {
        void SendOtp(string toEmail, string otp, string purpose);
        void SendEmail(string toEmail, string subject, string body);

        void SendEMIReminder( string customerName,string toEmail,decimal emiAmount,DateTime dueDate);


    }
}
