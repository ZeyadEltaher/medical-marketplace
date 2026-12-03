using Medical.BLL.Infrastructure.Lock.Interfaces;
using Medical.BLL.Services;
using Medical.DAL.Context;
using Medical.DAL.Entities;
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

public sealed class UserProfileServicesRegressionTests
{
    private readonly Mock<UserManager<ApplicationUser>> _users;
    private readonly Mock<SignInManager<ApplicationUser>> _signIn;
    private readonly Mock<IUserProfileRepository> _profiles = new();
    private readonly Mock<ILicenseRepository> _licenses = new();
    private readonly UserProfileServices _sut;

    public UserProfileServicesRegressionTests()
    {
        _users = CreateUserManager();
        _signIn = CreateSignInManager(_users.Object);
        var context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _sut = new UserProfileServices(context, _users.Object, _signIn.Object,
            _licenses.Object, _profiles.Object, Mock.Of<ILockProvider>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CheckCompletionByUserId_ReturnsStoredProfileCompletion(bool completed)
    {
        _profiles.Setup(x => x.GetByUserIdAsync("user-1"))
            .ReturnsAsync(new UserProfile { UserId = "user-1", IsCompleted = completed });

        var result = await _sut.CheckCompletionByUserIdAsync("user-1");

        Assert.True(result.IsSuccess);
        Assert.Equal(completed, result.Data!.Value);
    }

    [Fact]
    public async Task CheckCompletionByUserId_WhenProfileIsMissing_ReturnsFalse()
    {
        _profiles.Setup(x => x.GetByUserIdAsync("user-1")).ReturnsAsync((UserProfile?)null);

        var result = await _sut.CheckCompletionByUserIdAsync("user-1");

        Assert.True(result.IsSuccess);
        Assert.False(result.Data!.Value);
    }

    [Fact]
    public async Task CheckCompletionByEmail_WhenProfileIsMissing_ReturnsFalse()
    {
        _profiles.Setup(x => x.GetByEmailAsync("user@example.com")).ReturnsAsync((UserProfile?)null);

        var result = await _sut.CheckCompletionByEmailAsync("user@example.com");

        Assert.True(result.IsSuccess);
        Assert.False(result.Data!.Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IsLicenseOwner_ReflectsRepositoryOwnership(bool isOwner)
    {
        _licenses.Setup(x => x.LicenseExistsForUserAsync("license-1", "user-1")).ReturnsAsync(isOwner);

        var result = await _sut.IsLicenseOwnerAsync("license-1", "user-1");

        Assert.True(result.IsSuccess);
        Assert.Equal(isOwner, result.Data!.Value);
    }

    [Fact]
    public async Task GetProfileEditModel_WhenProfileIsMissing_ReturnsFailure()
    {
        _profiles.Setup(x => x.GetWithUserByUserIdAsync("user-1")).ReturnsAsync((UserProfile?)null);

        var result = await _sut.GetProfileEditModelAsync("user-1");

        Assert.False(result.IsSuccess);
        Assert.Equal("Profile wasn't found.", result.ErrorMessage);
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
