namespace ASP_HW15.Services
{
    public class EmailService : IEmailService
    {
        public string SendEmail(string to) => $"Email sent to {to}";
    }
}
