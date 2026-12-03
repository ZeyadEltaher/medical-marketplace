using Medical.BLL.Common;
using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;
using Medical.BLL.Services;
using Medical.DAL.Constants;
using Medical.DAL.Entities;
using Medical.DAL.Identity;
using Medical.DAL.Repository;
using Medical.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Medical.BLL.Tests.Infrastructure;
using Xunit;

namespace Medical.BLL.Tests.Services;

public sealed class UserRequestServicesRegressionTests
{
    private const string BuyerId = "buyer-1";
    private const string SellerId = "seller-1";
    private const string LicenseId = "license-1";
    private const string RequestId = "request-1";

    private readonly Mock<ILockProvider> _locks = new();
    private readonly Mock<ILicenseRepository> _licenses = new();
    private readonly Mock<ILicenseTransferRequestRepository> _requests = new();
    private readonly UserRequestServices _sut;

    public UserRequestServicesRegressionTests()
    {
        GrantLock();
        _sut = new UserRequestServices(_locks.Object, _licenses.Object, _requests.Object,
            Mock.Of<ILogger<UserRequestServices>>());
    }

    [Fact]
    public async Task SendRequest_WhenLockCannotBeAcquired_DoesNotReadOrCreateRequest()
    {
        DenyLock();
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        _licenses.Verify(x => x.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _requests.Verify(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Fact]
    public async Task SendRequest_WhenLicenseDoesNotExist_ReturnsNotFound()
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId)).ReturnsAsync((License?)null);
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.LicenseNotFound, result.FailureReason);
        _requests.Verify(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Fact]
    public async Task SendRequest_WhenBuyerIsOwner_RejectsRequest()
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId))
            .ReturnsAsync(new License { Id = LicenseId, OwnerId = BuyerId, LicenseStatus = LicenseStatus.Approved });
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.Unauthorized, result.FailureReason);
        _requests.Verify(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Theory]
    [InlineData(LicenseStatus.Pending)]
    [InlineData(LicenseStatus.Rejected)]
    public async Task SendRequest_WhenLicenseIsNotApproved_RejectsRequest(LicenseStatus status)
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId))
            .ReturnsAsync(new License { Id = LicenseId, OwnerId = SellerId, LicenseStatus = status });
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.LicenseNotApproved, result.FailureReason);
        _requests.Verify(x => x.GetLicensePendingRequestForBuyerAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SendRequest_WhenBuyerAlreadyHasPendingRequest_ReturnsExistingRequestId()
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId))
            .ReturnsAsync(new License { Id = LicenseId, OwnerId = SellerId, LicenseStatus = LicenseStatus.Approved });
        _requests.Setup(x => x.GetLicensePendingRequestForBuyerAsync(LicenseId, BuyerId))
            .ReturnsAsync(new LicenseTransferRequest { Id = RequestId });
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.RequestAlreadySent, result.FailureReason);
        Assert.Equal(RequestId, result.RequestId);
        _requests.Verify(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Fact]
    public async Task SendRequest_WhenValid_CreatesPendingRequestWithCorrectBuyerAndSeller()
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId))
            .ReturnsAsync(new License { Id = LicenseId, OwnerId = SellerId, LicenseStatus = LicenseStatus.Approved });
        _requests.Setup(x => x.GetLicensePendingRequestForBuyerAsync(LicenseId, BuyerId))
            .ReturnsAsync((LicenseTransferRequest?)null);
        LicenseTransferRequest? created = null;
        _requests.Setup(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>()))
            .Callback<LicenseTransferRequest>(request => created = request).ReturnsAsync(1);
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.NotNull(created);
        Assert.Equal(LicenseId, created.LicenseId);
        Assert.Equal(SellerId, created.SellerUserId);
        Assert.Equal(BuyerId, created.BuyerUserId);
        Assert.Equal(RequestStatus.Pending, created.Status);
    }

    [Fact]
    public async Task SendRequest_WhenRepositoryDoesNotSave_ReturnsFailure()
    {
        _licenses.Setup(x => x.GetByIdAsync(LicenseId))
            .ReturnsAsync(new License { Id = LicenseId, OwnerId = SellerId, LicenseStatus = LicenseStatus.Approved });
        _requests.Setup(x => x.GetLicensePendingRequestForBuyerAsync(LicenseId, BuyerId))
            .ReturnsAsync((LicenseTransferRequest?)null);
        _requests.Setup(x => x.RequestAsync(It.IsAny<LicenseTransferRequest>())).ReturnsAsync(0);
        var result = await _sut.SendRequestAsync(LicenseId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task ApproveRequest_OnlySellerCanApprovePendingRequest()
    {
        var request = PendingRequest();
        _requests.Setup(x => x.GetByIdForApprovalAsync(RequestId)).ReturnsAsync(request);
        _requests.Setup(x => x.ApproveAsync(request)).ReturnsAsync(1);
        var denied = await _sut.ApproveRequestAsync(RequestId, BuyerId, CancellationToken.None);
        Assert.False(denied.IsSuccess);
        Assert.Equal(RequestFailureReason.Unauthorized, denied.FailureReason);
        _requests.Verify(x => x.ApproveAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
        var approved = await _sut.ApproveRequestAsync(RequestId, SellerId, CancellationToken.None);
        Assert.True(approved.IsSuccess);
        _requests.Verify(x => x.ApproveAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(RequestStatus.Approved)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Cancelled)]
    public async Task ApproveRequest_NonPendingRequestCannotBeApproved(RequestStatus status)
    {
        var request = PendingRequest();
        request.Status = status;
        _requests.Setup(x => x.GetByIdForApprovalAsync(RequestId)).ReturnsAsync(request);
        var result = await _sut.ApproveRequestAsync(RequestId, SellerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.RequestNotPending, result.FailureReason);
        _requests.Verify(x => x.ApproveAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Fact]
    public async Task RejectRequest_OnlySellerCanRejectPendingRequest()
    {
        var request = PendingRequest();
        _requests.Setup(x => x.GetByIdAsync(RequestId)).ReturnsAsync(request);
        _requests.Setup(x => x.RejectAsync(request)).ReturnsAsync(1);
        var denied = await _sut.RejectRequestAsync(RequestId, BuyerId, CancellationToken.None);
        Assert.False(denied.IsSuccess);
        Assert.Equal(RequestFailureReason.Unauthorized, denied.FailureReason);
        _requests.Verify(x => x.RejectAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
        var rejected = await _sut.RejectRequestAsync(RequestId, SellerId, CancellationToken.None);
        Assert.True(rejected.IsSuccess);
        _requests.Verify(x => x.RejectAsync(request), Times.Once);
    }

    [Fact]
    public async Task CancelRequest_OnlyBuyerCanCancelPendingRequest()
    {
        var request = PendingRequest();
        _requests.Setup(x => x.GetByIdAsync(RequestId)).ReturnsAsync(request);
        _requests.Setup(x => x.CancelAsync(request)).ReturnsAsync(1);
        var denied = await _sut.CancelRequestAsync(RequestId, SellerId, CancellationToken.None);
        Assert.False(denied.IsSuccess);
        Assert.Equal(RequestFailureReason.Unauthorized, denied.FailureReason);
        _requests.Verify(x => x.CancelAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
        var cancelled = await _sut.CancelRequestAsync(RequestId, BuyerId, CancellationToken.None);
        Assert.True(cancelled.IsSuccess);
        _requests.Verify(x => x.CancelAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(RequestStatus.Approved)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Cancelled)]
    public async Task CancelRequest_NonPendingRequestCannotBeCancelled(RequestStatus status)
    {
        var request = PendingRequest();
        request.Status = status;
        _requests.Setup(x => x.GetByIdAsync(RequestId)).ReturnsAsync(request);
        var result = await _sut.CancelRequestAsync(RequestId, BuyerId, CancellationToken.None);
        Assert.False(result.IsSuccess);
        Assert.Equal(RequestFailureReason.RequestNotPending, result.FailureReason);
        _requests.Verify(x => x.CancelAsync(It.IsAny<LicenseTransferRequest>()), Times.Never);
    }

    [Fact]
    public async Task ViewRequest_AllowsOnlyBuyerOrSeller()
    {
        var request = PendingRequest();
        request.License = new License { TradeName = "Medicine" };
        request.Seller = new ApplicationUser { UserName = "seller" };
        request.Buyer = new ApplicationUser { UserName = "buyer" };
        _requests.Setup(x => x.GetByIdAsync(RequestId)).ReturnsAsync(request);
        var buyerView = await _sut.ViewRequestAsync(RequestId, BuyerId);
        var sellerView = await _sut.ViewRequestAsync(RequestId, SellerId);
        var outsiderView = await _sut.ViewRequestAsync(RequestId, "outsider");
        Assert.True(buyerView.IsSuccess);
        Assert.True(buyerView.IsBuyer);
        Assert.False(buyerView.IsSeller);
        Assert.True(sellerView.IsSuccess);
        Assert.True(sellerView.IsSeller);
        Assert.False(sellerView.IsBuyer);
        Assert.False(outsiderView.IsSuccess);
        Assert.Equal(RequestFailureReason.Unauthorized, outsiderView.FailureReason);
    }

    private static LicenseTransferRequest PendingRequest() => new()
    {
        Id = RequestId,
        LicenseId = LicenseId,
        SellerUserId = SellerId,
        BuyerUserId = BuyerId,
        Status = RequestStatus.Pending
    };

    private void GrantLock()
    {
        _locks.Setup(x => x.TryAcquireAsync(It.IsAny<string>(), It.IsAny<LockType>(),
                It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FakeLockHandler());
    }

    private void DenyLock()
    {
        _locks.Setup(x => x.TryAcquireAsync(It.IsAny<string>(), It.IsAny<LockType>(),
                It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ILockHandler?)null);
    }
}
