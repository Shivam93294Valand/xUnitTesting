using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication_Calc.Services;

namespace WebApplication_Calc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalcController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public CalcController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("Add")]
        public IActionResult Add(int a, int b)
        {
            if (a < 0 || b < 0) return BadRequest("Number must be possitive");
            _notificationService.SendNotification("Hello from Add method");
            var res = a + b;
            return Ok(res);
        }

        [HttpGet("Sub")]
        public IActionResult Sub(int a, int b)
        {
            var res = a - b;
            return Ok(res);
        }

        [HttpGet("Mul")]
        public IActionResult Mul(int a, int b)
        {
            var res = a * b;
            return Ok(res);
        }
    }
}