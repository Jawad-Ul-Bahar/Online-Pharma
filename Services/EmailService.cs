using System.Net;
using System.Net.Mail;

namespace Project.Services
{
    /// <summary>
    /// Sends notification email only when SMTP is configured outside source code
    /// (environment variables / user-secrets: Email__Host, Email__From,
    /// Email__Username, Email__Password, Email__AdminTo). When it is not
    /// configured, sending is skipped and the form submission still succeeds.
    /// No credentials live in this repository.
    /// </summary>
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;
        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        { _config = config; _logger = logger; }

        public string? AdminTo => _config["Email:AdminTo"] ?? _config["Email:From"];
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_config["Email:Host"]) &&
            !string.IsNullOrWhiteSpace(_config["Email:From"]) &&
            !string.IsNullOrWhiteSpace(_config["Email:Username"]) &&
            !string.IsNullOrWhiteSpace(_config["Email:Password"]);

        public bool TrySend(string? to, string subject, string body, bool isHtml = false)
        {
            if (!IsConfigured || string.IsNullOrWhiteSpace(to))
            {
                _logger.LogInformation("Email skipped (SMTP not configured): {Subject}", subject);
                return false;
            }
            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_config["Email:From"]!, "InnovaMedix Pharmora"),
                    Subject = subject, Body = body, IsBodyHtml = isHtml
                };
                message.To.Add(to);
                using var smtp = new SmtpClient(_config["Email:Host"],
                    int.TryParse(_config["Email:Port"], out var port) ? port : 587)
                {
                    Credentials = new NetworkCredential(_config["Email:Username"], _config["Email:Password"]),
                    EnableSsl = true
                };
                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Email send failed: {Subject}", subject);
                return false;
            }
        }
    }
}
