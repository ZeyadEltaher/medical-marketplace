using Medical.BLL.Results;

namespace Medical.BLL.Services
{
    public interface IEmailServices
    {
        Task<Result> SendEmailAsync(string to, string subject, string body);
    }
}
