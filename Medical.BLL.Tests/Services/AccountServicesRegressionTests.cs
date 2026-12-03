using Medical.BLL.DTOs.Account;
using Medical.BLL.Infrastructure.Lock.Interfaces;
using Medical.BLL.Services.Implementations;
using Medical.DAL.Context;
using Medical.DAL.Identity;
using Medical.DAL.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Medical.BLL.Tests.Services;

public sealed class AccountServicesRegressionTests
{
    private readonly Mock<UserManager<ApplicationUser>> _users;
    private readonly Mock<SignInManager<ApplicationUser>> _signIn;
    private readonly Mock<IPasswordHasher<ApplicationUser>> _hasher = new();
    private readonly AccountServices _sut;

    public AccountServicesRegressionTests()
    {
        _users = CreateUserManager();
        _signIn = CreateSignInManager(_users.Object);
        var context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _sut = new AccountServices(context, _users.Object, _hasher.Object, _signIn.Object,
            Mock.Of<IUserProfileRepository>(), Mock.Of<ILockProvider>());
    }

    [Fact]
    public async Task Login_WhenAccountDoesNotExist_UsesGenericCredentialFailure()
    {
        _users.Setup(x => x.FindByEmailAsync("missing@example.com")).ReturnsAsync((ApplicationUser?)null);
        _hasher.Setup(x => x.HashPassword(It.IsAny<ApplicationUser>(), "DummyPassword123!")).Returns("dummy-hash");

        var result = await _sut.LoginAsync(new LoginDto { Email = "missing@example.com", Password = "secret" });

        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid email or password.", result.ErrorMessage);
        _hasher.Verify(x => x.HashPassword(It.IsAny<ApplicationUser>(), "DummyPassword123!"), Times.Once);
        _signIn.Verify(x => x.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task Login_WhenEmailIsNotConfirmed_DoesNotAttemptPasswordSignIn()
    {
        var user = new ApplicationUser { Id = "user-1", Email = "pending@example.com", EmailConfirmed = false };
        _users.Setup(x => x.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        _users.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(false);

        var result = await _sut.LoginAsync(new LoginDto { Email = user.Email, Password = "secret" });

        Assert.False(result.IsSuccess);
        Assert.Equal("Invalid email or password.", result.ErrorMessage);
        _signIn.Verify(x => x.PasswordSignInAsync(user, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task Login_WhenSuccessful_UpdatesLastLoginTimestamp()
    {
        var user = new ApplicationUser { Id = "user-1", Email = "confirmed@example.com", EmailConfirmed = true };
        _users.Setup(x => x.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        _users.Setup(x => x.IsEmailConfirmedAsync(user)).ReturnsAsync(true);
        _signIn.Setup(x => x.PasswordSignInAsync(user, "secret", true, true)).ReturnsAsync(SignInResult.Success);
        _users.Setup(x => x.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

        var before = DateTime.UtcNow;
        var result = await _sut.LoginAsync(new LoginDto { Email = user.Email, Password = "secret", RememberMe = true });

        Assert.True(result.IsSuccess);
        Assert.InRange(user.LastLoginAt, before, DateTime.UtcNow);
        _users.Verify(x => x.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task ChangePassword_WhenUserDoesNotExist_ReturnsFailure()
    {
        _users.Setup(x => x.FindByIdAsync("missing")).ReturnsAsync((ApplicationUser?)null);

        var result = await _sut.ChangePasswordAsync("missing",
            new ChangePasswordDto { CurrentPassword = "old", NewPassword = "new" });

        Assert.False(result.IsSuccess);
        Assert.Equal("No such an account", result.ErrorMessage);
        _users.Verify(x => x.ChangePasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ChangePassword_WhenCurrentPasswordIsWrong_MapsErrorToCurrentPassword()
    {
        var user = new ApplicationUser { Id = "user-1" };
        _users.Setup(x => x.FindByIdAsync(user.Id)).ReturnsAsync(user);
        _users.Setup(x => x.ChangePasswordAsync(user, "wrong", "new"))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "PasswordMismatch", Description = "Current password is incorrect." }));

        var result = await _sut.ChangePasswordAsync(user.Id,
            new ChangePasswordDto { CurrentPassword = "wrong", NewPassword = "new" });

        Assert.False(result.IsSuccess);
        Assert.Equal(nameof(ChangePasswordDto.CurrentPassword), result.Key);
        Assert.Equal("Current password is incorrect.", result.ErrorMessage);
        _signIn.Verify(x => x.RefreshSignInAsync(It.IsAny<ApplicationUser>()), Times.Never);
    }

    [Fact]
    public async Task ChangePassword_WhenSuccessful_RefreshesCurrentSignIn()
    {
        var user = new ApplicationUser { Id = "user-1" };
        _users.Setup(x => x.FindByIdAsync(user.Id)).ReturnsAsync(user);
        _users.Setup(x => x.ChangePasswordAsync(user, "old", "new")).ReturnsAsync(IdentityResult.Success);
        _signIn.Setup(x => x.RefreshSignInAsync(user)).Returns(Task.CompletedTask);

        var result = await _sut.ChangePasswordAsync(user.Id,
            new ChangePasswordDto { CurrentPassword = "old", NewPassword = "new" });

        Assert.True(result.IsSuccess);
        _signIn.Verify(x => x.RefreshSignInAsync(user), Times.Once);
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        return new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            Mock.Of<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
    }

    private static Mock<SignInManager<ApplicationUser>> CreateSignInManager(UserManager<ApplicationUser> userManager)
    {
        return new Mock<SignInManager<ApplicationUser>>(
            userManager,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());
    }
}
