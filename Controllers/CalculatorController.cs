using Microsoft.AspNetCore.Mvc;
using ASP_HW15.Services;

namespace ASP_HW15.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly ICalculatorService _calculatorService;

        public CalculatorController(ICalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(int a, int b, string operation)
        {
            try
            {
                if (operation == "add")
                    ViewData["Result"] = _calculatorService.Add(a, b);
                else if (operation == "divide")
                    ViewData["Result"] = _calculatorService.Divide(a, b);
            }
            catch (DivideByZeroException ex)
            {
                ViewData["Error"] = ex.Message;
            }
            return View();
        }
    }
}
