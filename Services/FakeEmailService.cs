namespace ASP_HW15.Services
{
    public class FakeEmailService : IEmailService
    {
        public string SendEmail(string to) => "Test email sent";
    }
}
