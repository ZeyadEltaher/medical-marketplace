using Medical.BLL.DTOs.UserRequest;
using Medical.DAL.Entities;

namespace Medical.BLL.Mappers;

public static class UserRequestMapper
{
    public static RequestListDto ToRequestListDto(this LicenseTransferRequest? request)
    {
        if (request is null) return null!;

        return new RequestListDto
        {
            Id = request.Id,
            TradeName = request.License.TradeName,
            LicenseCategory = request.License.LicenseCategory,
            SellerUserName = request.Seller.UserName ?? string.Empty,
            BuyerUserName = request.Buyer.UserName ?? string.Empty,
            AskingPrice = request.License.AskingPrice,
            LicenseStatus = request.License.LicenseStatus,
            Status = request.Status,
            CreatedAt = request.CreatedAt
        };
    }

    public static RequestDetailsDto ToRequestDetailsDto(this LicenseTransferRequest? request)
    {
        if (request is null) return null!;

        return new RequestDetailsDto
        {
            Id = request.Id,
            TradeName = request.License.TradeName,
            LicenseCategory = request.License.LicenseCategory,
            ActiveIngredients = request.License.ActiveIngredients,
            DosageForm = request.License.DosageForm,
            RegistrationNumber = request.License.RegistrationNumber,
            IssueDate = request.License.IssueDate,
            ExpiryDate = request.License.ExpiryDate,
            CurrentOwnerCompany = request.License.CurrentOwnerCompany,
            AskingPrice = request.License.AskingPrice,
            SellerUserName = request.Seller.UserName ?? string.Empty,
            BuyerUserName = request.Buyer.UserName ?? string.Empty,
            LicenseStatus = request.License.LicenseStatus,
            Status = request.Status,
            CreatedAt = request.CreatedAt
        };
    }
}