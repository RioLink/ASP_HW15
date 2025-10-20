namespace ASP_HW15.Services
{
    public class DateTimeService : IDateTimeService
    {
        public string GetCurrentDateTime() => DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    }
}
