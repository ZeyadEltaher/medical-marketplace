using Medical.DAL.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace Medical.BLL.Tests.Infrastructure;

internal sealed class FakeSignInManager : SignInManager<ApplicationUser>
{
    public FakeSignInManager(UserManager<ApplicationUser> userManager)
        : base(
            userManager,
            new HttpContextAccessor(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            NullLogger<SignInManager<ApplicationUser>>.Instance,
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>())
    {
    }

    public SignInResult PasswordSignInResult { get; set; } = SignInResult.Success;
    public int PasswordSignInCalls { get; private set; }
    public int RefreshSignInCalls { get; private set; }

    public override Task<SignInResult> PasswordSignInAsync(
        ApplicationUser user, string password, bool isPersistent, bool lockoutOnFailure)
    {
        PasswordSignInCalls++;
        return Task.FromResult(PasswordSignInResult);
    }

    public override Task RefreshSignInAsync(ApplicationUser user)
    {
        RefreshSignInCalls++;
        return Task.CompletedTask;
    }
}
