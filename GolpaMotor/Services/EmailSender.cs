using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GolpaMotor.Services
{
    // Simple development email sender that logs emails instead of sending them.
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation("EmailSender sending email to {Email} subject {Subject}. Message: {Message}", email, subject, htmlMessage);
            return Task.CompletedTask;
        }
    }
}
