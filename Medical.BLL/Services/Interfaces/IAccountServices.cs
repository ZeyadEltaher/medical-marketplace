using Medical.BLL.ResultModels.Account;
using Medical.BLL.DTOs.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Medical.BLL.Services
{
    public interface IAccountServices
    {
        Task<RegisterResult> RegisterAsync(RegisterDto model, CancellationToken cancellationToken);
        Task<IdentityResult> ConfirmEmailAsync(string userId, string token);
        Task<LoginResult> LoginAsync(LoginDto model);
        Task<AuthenticationProperties> ExternalLoginAsync(string provider, string redirectUrl);
        Task<ExternalLoginResult> ExternalLoginCallbackAsync(CancellationToken cancellationToken);
        Task LogoutAsync(ClaimsPrincipal User);
        Task<bool> HasPasswordAsync(string id);
        Task<IdentityResult> AddPasswordAsync(string id, AddPasswordDto model);
        Task<ChangePasswordResult> ChangePasswordAsync(string id, ChangePasswordDto model);

    }
}
