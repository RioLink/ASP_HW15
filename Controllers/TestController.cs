using ASP_HW15.Services;
using Microsoft.AspNetCore.Mvc;

public class TestController : Controller
{
    private readonly IRandomNumberService _randomNumberService;

    public TestController(IRandomNumberService randomNumberService)
    {
        _randomNumberService = randomNumberService;
    }

    public IActionResult Index()
    {
        ViewData["RandomNumber"] = _randomNumberService.GetRandomNumber();
        return View();
    }
}
