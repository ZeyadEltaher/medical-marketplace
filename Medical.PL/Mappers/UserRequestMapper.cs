using Medical.BLL.DTOs.UserRequest;
using Medical.PL.ViewModels.UserRequest;

namespace Medical.PL.Mappers;

public static class UserRequestMapper
{
    public static RequestListViewModel ToViewModel(this RequestListDto dto) => new()
    {
        Id = dto.Id, TradeName = dto.TradeName, LicenseCategory = dto.LicenseCategory,
        SellerUserName = dto.SellerUserName, BuyerUserName = dto.BuyerUserName, AskingPrice = dto.AskingPrice,
        LicenseStatus = dto.LicenseStatus, Status = dto.Status, CreatedAt = dto.CreatedAt
    };

    public static RequestDetailsViewModel ToViewModel(this RequestDetailsDto dto) => new()
    {
        Id = dto.Id, TradeName = dto.TradeName, LicenseCategory = dto.LicenseCategory,
        ActiveIngredients = dto.ActiveIngredients, DosageForm = dto.DosageForm, RegistrationNumber = dto.RegistrationNumber,
        IssueDate = dto.IssueDate, ExpiryDate = dto.ExpiryDate, CurrentOwnerCompany = dto.CurrentOwnerCompany,
        AskingPrice = dto.AskingPrice, SellerUserName = dto.SellerUserName, BuyerUserName = dto.BuyerUserName,
        LicenseStatus = dto.LicenseStatus, Status = dto.Status, CreatedAt = dto.CreatedAt
    };
}
