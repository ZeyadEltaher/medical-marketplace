using Medical.BLL.Results;

namespace Medical.BLL.Infrastructure.Email;

public interface IEmailServices
{
    Task<Result> SendEmailAsync(string to, string subject, string body);
}
