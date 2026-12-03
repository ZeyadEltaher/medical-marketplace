using System.Net;
using System.Net.Mail;
using Medical.BLL.Results;
using Medical.BLL.Infrastructure.Email;

namespace Medical.PL.Infrastructure.Email;

public sealed class SmtpEmailServices(IConfiguration configuration) : IEmailServices
{
    public async Task<Result> SendEmailAsync(string to, string subject, string body)
    {
        using var message = new MailMessage();

        message.From = new MailAddress(configuration["Email:Username"]!, "Medical Company");
        message.To.Add(to);
        message.Subject = subject;
        message.Body = body;
        message.IsBodyHtml = true;

        using var smtp = new SmtpClient(configuration["Email:Host"]);
        smtp.Port = configuration.GetValue<int>("Email:Port");
        smtp.EnableSsl = true;
        smtp.Credentials = new NetworkCredential(
            userName: configuration["Email:Username"],
            password: configuration["Email:Password"]
        );

        await smtp.SendMailAsync(message);
        return Result.Success();
    }
}
