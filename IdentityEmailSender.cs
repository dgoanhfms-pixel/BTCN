using Microsoft.AspNetCore.Identity.UI.Services;

namespace _89244020158_DuongThiKimOanh.Extension;

public class IdentityEmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public IdentityEmailSender(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var gmail = _config["Email:Address"];
        var appPassword = _config["Email:AppPassword"];

        if (string.IsNullOrWhiteSpace(gmail) || string.IsNullOrWhiteSpace(appPassword) || gmail == "your@gmail.com")
        {
            Console.WriteLine("IdentityEmailSender: Email configuration is missing.");
            return;
        }

        await EmailServiceNew.SendMailGoogleSmtp(gmail, email, subject, htmlMessage, gmail, appPassword);
    }
}
