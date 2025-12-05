using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

public EmailController(IEmailService emailService)
{
    _emailService = emailService;
}


        public async Task<IActionResult> Send()
        {
            await _emailService.SendEmailAsync(
                "ngohuynhduyhaiqn@gmail.com",
                "Hello Anh LA BuBU",
                "The mount"
            );

            return Content("Email sent!");
        }
    }
}
