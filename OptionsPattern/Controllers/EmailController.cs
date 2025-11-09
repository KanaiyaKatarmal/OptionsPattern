using Microsoft.AspNetCore.Mvc;

namespace OptionsPattern.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmailController : ControllerBase
    {
       
        private readonly ILogger<EmailController> _logger;
        private readonly EmailService _emailService;

        public EmailController(ILogger<EmailController> logger, EmailService emailService)
        {
            _logger = logger;
            _emailService = emailService;
        }

        [HttpGet(Name = "sendEmail")]
        public ActionResult Get()
        {
            _emailService.SendEmail("katarmal.kanaiya@gmail.com", "Welcome", "Hello Kanaiya");
            return Ok();
        }
    }
}
