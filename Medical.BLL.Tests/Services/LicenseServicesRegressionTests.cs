using Medical.BLL.Common;
using Medical.BLL.DTOs.License;
using Medical.BLL.Infrastructure.Cache.Interfaces;
using Medical.BLL.Infrastructure.Files;
using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;
using Medical.BLL.Services;
using Medical.DAL.Constants;
using Medical.DAL.Entities;
using Medical.DAL.Repository;
using Microsoft.Extensions.Logging;
using Moq;
using Medical.BLL.Tests.Infrastructure;
using Xunit;

namespace Medical.BLL.Tests.Services;

public sealed class LicenseServicesRegressionTests
{
    private const string LicenseId = "license-1";
    private const string OwnerId = "owner-1";
    private readonly Mock<IUserProfileRepository> _profiles = new();
    private readonly Mock<ILicenseRepository> _licenses = new();
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<ILockProvider> _locks = new();
    private readonly LicenseServices _sut;

    public LicenseServicesRegressionTests()
    {
        _locks.Setup(x => x.TryAcquireAsync(It.IsAny<string>(), It.IsAny<LockType>(),
                It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FakeLockHandler());
        _sut = new LicenseServices(_profiles.Object, _licenses.Object, _products.Object,
            Mock.Of<ILogger<LicenseServices>>(), _locks.Object, Mock.Of<IDistributedCache>(), Mock.Of<ILicenseDocumentStorage>());
    }

    [Fact]
    public async Task UpdateLicense_RejectsNonOwnerWithoutChangingLicense()
    {
        var license = ExistingLicense();
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        var result = await _sut.UpdateAsync(EditModel(), LicenseId, "another-user", CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(LicenseFailureReason.Unauthorized, result.FailureReason);
        Assert.Equal(LicenseStatus.Approved, license.LicenseStatus);
        _licenses.Verify(x => x.UpdateAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task UpdateLicense_ResetsPreviouslyApprovedLicenseToPending()
    {
        var license = ExistingLicense();
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        _products.Setup(x => x.GetIdByNameAsync("Updated Product")).ReturnsAsync("product-2");
        _licenses.Setup(x => x.UpdateAsync(license)).ReturnsAsync(1);
        var result = await _sut.UpdateAsync(EditModel(), LicenseId, OwnerId, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(LicenseStatus.Pending, license.LicenseStatus);
        Assert.Equal("Updated Product", license.TradeName);
        Assert.Equal("product-2", license.ProductId);
        _licenses.Verify(x => x.UpdateAsync(license), Times.Once);
    }

    [Fact]
    public async Task UpdateLicense_WhenProductDoesNotExist_DoesNotMutateLicense()
    {
        var license = ExistingLicense();
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        _products.Setup(x => x.GetIdByNameAsync("Updated Product")).ReturnsAsync((string?)null);
        var result = await _sut.UpdateAsync(EditModel(), LicenseId, OwnerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(LicenseFailureReason.InvalidModel, result.FailureReason);
        Assert.Equal(LicenseStatus.Approved, license.LicenseStatus);
        _licenses.Verify(x => x.UpdateAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task ApproveLicense_OnlyApprovesPendingLicense()
    {
        var license = ExistingLicense();
        license.LicenseStatus = LicenseStatus.Pending;
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        _licenses.Setup(x => x.ApproveAsync(license)).ReturnsAsync(1);
        var result = await _sut.ApproveLicenseAsync(LicenseId, CancellationToken.None);
        Assert.True(result.IsSuccess);
        _licenses.Verify(x => x.ApproveAsync(license), Times.Once);
    }

    [Theory]
    [InlineData(LicenseStatus.Approved)]
    [InlineData(LicenseStatus.Rejected)]
    public async Task ApproveLicense_RejectsNonPendingLicense(LicenseStatus status)
    {
        var license = ExistingLicense();
        license.LicenseStatus = status;
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        var result = await _sut.ApproveLicenseAsync(LicenseId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(LicenseFailureReason.LicenseNotPending, result.FailureReason);
        _licenses.Verify(x => x.ApproveAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task RejectLicense_OnlyRejectsPendingLicense()
    {
        var license = ExistingLicense();
        license.LicenseStatus = LicenseStatus.Pending;
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync(license);
        _licenses.Setup(x => x.RejectAsync(license)).ReturnsAsync(1);
        var result = await _sut.RejectLicenseAsync(LicenseId, CancellationToken.None);
        Assert.True(result.IsSuccess);
        _licenses.Verify(x => x.RejectAsync(license), Times.Once);
    }

    private static License ExistingLicense() => new()
    {
        Id = LicenseId, OwnerId = OwnerId, ProductId = "product-1",
        TradeName = "Original Product", LicenseCategory = LicenseCategory.Therapeutic,
        LicenseStatus = LicenseStatus.Approved, LicenseDocument = "/uploads/license.pdf"
    };

    private static LicenseEditDto EditModel() => new()
    {
        Id = LicenseId, ProductName = "Updated Product", TradeName = "Updated Product",
        LicenseCategory = LicenseCategory.Cosmetic, ActiveIngredients = "Ingredient",
        DosageForm = "Tablet", RegistrationNumber = "REG-100",
        IssueDate = new DateOnly(2025, 1, 1), ExpiryDate = new DateOnly(2030, 1, 1),
        CurrentOwnerCompany = "Updated Company", AskingPrice = 1000m
    };
}
