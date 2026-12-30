using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public class GmailService
{
    private readonly string senderEmail = "your-email@gmail.com";  // بريدك الإلكتروني
    private readonly string senderPassword = "your-app-password";  // كلمة مرور التطبيق التي أنشأتها

    public async Task<bool> SendOtpAsync(string recipientEmail, string otp)
    {
        try
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,  // Port 587 for secure connection
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true // Enable SSL for security
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = "Your OTP Code",
                Body = $"Your OTP code is: {otp}",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(recipientEmail);

            await smtpClient.SendMailAsync(mailMessage);
            return true;
        }
        catch (SmtpException ex)
        {
            // Log the error or display a suitable message
            Console.WriteLine($"Failed to send OTP: {ex.Message}");
            return false;
        }
    }
}
