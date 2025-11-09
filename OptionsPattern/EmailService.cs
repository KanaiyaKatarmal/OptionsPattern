using Microsoft.Extensions.Options;

namespace OptionsPattern
{
    public class EmailService
    {
        private readonly SmtpSettings _settings;

        public EmailService(IOptions<SmtpSettings> options)
        {
            _settings = options.Value;
        }

        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email via {_settings.Host}:{_settings.Port}");
            // SMTP logic here...
        }
    }
}
