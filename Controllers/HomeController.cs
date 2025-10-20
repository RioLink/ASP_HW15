using ASP_HW15.Services;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly IMessageService _messageService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IRandomNumberService _randomNumberService;
    private readonly IEmailService _emailService;

    public HomeController(
        IMessageService messageService,
        IDateTimeService dateTimeService,
        IRandomNumberService randomNumberService,
        IEmailService emailService)
    {
        _messageService = messageService;
        _dateTimeService = dateTimeService;
        _randomNumberService = randomNumberService;
        _emailService = emailService;
    }

    public IActionResult Index()
    {
        ViewData["Message"] = _messageService.GetMessage();
        ViewData["DateTime"] = _dateTimeService.GetCurrentDateTime();
        ViewData["RandomNumber"] = _randomNumberService.GetRandomNumber();
        ViewData["EmailStatus"] = _emailService.SendEmail("test@example.com");

        return View();
    }
}
