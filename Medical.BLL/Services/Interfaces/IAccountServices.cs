using Medical.BLL.Results;
using Medical.BLL.DTOs.Account;
using Medical.BLL.DTOs.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Medical.BLL.Services
{
    public interface IAccountServices
    {
        Task<Result<RegisterResultDto>> RegisterAsync(RegisterDto model, CancellationToken cancellationToken);
        Task<Result> ConfirmEmailAsync(string userId, string token);
        Task<Result> LoginAsync(LoginDto model);
        Task<Result<ExternalLoginDto>> ExternalLoginAsync(string provider, string redirectUrl);
        Task<Result> ExternalLoginCallbackAsync(CancellationToken cancellationToken);
        Task<Result> LogoutAsync(ClaimsPrincipal User);
        Task<Result<BooleanResultDto>> HasPasswordAsync(string id);
        Task<Result> AddPasswordAsync(string id, AddPasswordDto model);
        Task<Result> ChangePasswordAsync(string id, ChangePasswordDto model);

    }
}
