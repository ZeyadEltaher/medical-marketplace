using Medical.DAL.Constants;
using Medical.DAL.Context;
using Medical.DAL.Entities;
using Medical.DAL.Identity;
using Medical.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Medical.BLL.Tests.Repositories;

public sealed class LicenseTransferRequestRepositoryRegressionTests
{
    [Fact]
    public async Task ApproveRequest_TransfersOwnershipAndCancelsOtherPendingRequests()
    {
        await using var context = CreateContext();
        var seller = new ApplicationUser { Id = "seller", UserName = "seller" };
        var buyer = new ApplicationUser { Id = "buyer", UserName = "buyer" };
        var otherBuyer = new ApplicationUser { Id = "other-buyer", UserName = "other-buyer" };
        var product = new Product { Id = "product", Name = "Medicine" };
        var license = new License
        {
            Id = "license",
            OwnerId = seller.Id,
            Owner = seller,
            ProductId = product.Id,
            Product = product,
            TradeName = "Medicine",
            RegistrationNumber = "REG-1",
            LicenseStatus = LicenseStatus.Approved
        };
        var accepted = new LicenseTransferRequest
        {
            Id = "accepted",
            License = license,
            LicenseId = license.Id,
            Seller = seller,
            SellerUserId = seller.Id,
            Buyer = buyer,
            BuyerUserId = buyer.Id,
            Status = RequestStatus.Pending
        };
        var competing = new LicenseTransferRequest
        {
            Id = "competing",
            License = license,
            LicenseId = license.Id,
            Seller = seller,
            SellerUserId = seller.Id,
            Buyer = otherBuyer,
            BuyerUserId = otherBuyer.Id,
            Status = RequestStatus.Pending
        };
        var historical = new LicenseTransferRequest
        {
            Id = "historical",
            License = license,
            LicenseId = license.Id,
            Seller = seller,
            SellerUserId = seller.Id,
            Buyer = otherBuyer,
            BuyerUserId = otherBuyer.Id,
            Status = RequestStatus.Rejected
        };

        context.AddRange(seller, buyer, otherBuyer, product, license, accepted, competing, historical);
        await context.SaveChangesAsync();

        var repository = new LicenseTransferRequestRepository(context);
        var requestToApprove = await repository.GetByIdForApprovalAsync(accepted.Id);
        Assert.NotNull(requestToApprove);

        var affected = await repository.ApproveAsync(requestToApprove);

        Assert.True(affected > 0);
        Assert.Equal(RequestStatus.Approved, requestToApprove.Status);
        Assert.Equal(buyer.Id, requestToApprove.License.OwnerId);
        Assert.Equal(RequestStatus.Cancelled, competing.Status);
        Assert.Equal(RequestStatus.Rejected, historical.Status);
    }

    [Theory]
    [InlineData("reject")]
    [InlineData("cancel")]
    public async Task RejectingOrCancellingRequest_DoesNotTransferLicenseOwnership(string operation)
    {
        await using var context = CreateContext();
        var seller = new ApplicationUser { Id = "seller", UserName = "seller" };
        var buyer = new ApplicationUser { Id = "buyer", UserName = "buyer" };
        var product = new Product { Id = "product", Name = "Medicine" };
        var license = new License
        {
            Id = "license",
            OwnerId = seller.Id,
            Owner = seller,
            ProductId = product.Id,
            Product = product,
            TradeName = "Medicine",
            RegistrationNumber = "REG-2",
            LicenseStatus = LicenseStatus.Approved
        };
        var request = new LicenseTransferRequest
        {
            Id = "request",
            License = license,
            LicenseId = license.Id,
            Seller = seller,
            SellerUserId = seller.Id,
            Buyer = buyer,
            BuyerUserId = buyer.Id,
            Status = RequestStatus.Pending
        };

        context.AddRange(seller, buyer, product, license, request);
        await context.SaveChangesAsync();

        var repository = new LicenseTransferRequestRepository(context);
        var trackedRequest = await repository.GetByIdAsync(request.Id);
        Assert.NotNull(trackedRequest);

        if (operation == "reject")
            await repository.RejectAsync(trackedRequest);
        else
            await repository.CancelAsync(trackedRequest);

        Assert.Equal(seller.Id, trackedRequest.License.OwnerId);
        Assert.Equal(
            operation == "reject" ? RequestStatus.Rejected : RequestStatus.Cancelled,
            trackedRequest.Status);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"MedicalRegression-{Guid.NewGuid():N}")
            .Options;
        return new ApplicationDbContext(options);
    }
}
