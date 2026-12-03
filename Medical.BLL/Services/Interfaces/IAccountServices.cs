using Medical.BLL.Results;
using Medical.BLL.DTOs.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Medical.BLL.Services
{
    public interface IAccountServices
    {
        Task<Result<RegisterDto>> RegisterAsync(RegisterDto model, CancellationToken cancellationToken);
        Task<IdentityResult> ConfirmEmailAsync(string userId, string token);
        Task<Result> LoginAsync(LoginDto model);
        Task<AuthenticationProperties> ExternalLoginAsync(string provider, string redirectUrl);
        Task<Result> ExternalLoginCallbackAsync(CancellationToken cancellationToken);
        Task LogoutAsync(ClaimsPrincipal User);
        Task<bool> HasPasswordAsync(string id);
        Task<IdentityResult> AddPasswordAsync(string id, AddPasswordDto model);
        Task<Result> ChangePasswordAsync(string id, ChangePasswordDto model);

    }
}
