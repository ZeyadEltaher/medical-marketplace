using Medical.BLL.DTOs.License;
using Medical.PL.ViewModels.License;

namespace Medical.PL.Mappers;

public static class LicenseMapper
{
    public static LicenseCreateDto ToDto(this LicenseCreateViewModel model) => new()
    {
        ModelId = model.ModelId, LicenseCategory = model.LicenseCategory, TradeName = model.TradeName,
        ProductName = model.ProductName, ActiveIngredients = model.ActiveIngredients, DosageForm = model.DosageForm,
        RegistrationNumber = model.RegistrationNumber, IssueDate = model.IssueDate, ExpiryDate = model.ExpiryDate,
        CurrentOwnerCompany = model.CurrentOwnerCompany, AskingPrice = model.AskingPrice,
        LicenseDocument = model.LicenseDocument, CachedDocumentFileName = model.CachedDocumentFileName,
        ProductsNames = model.ProductsNames
    };

    public static void ApplyTo(this LicenseCreateDto dto, LicenseCreateViewModel model)
    {
        model.ModelId = dto.ModelId;
        model.CachedDocumentFileName = dto.CachedDocumentFileName;
        model.LicenseDocument = dto.LicenseDocument;
        model.ProductsNames = dto.ProductsNames;
    }

    public static LicenseEditDto ToDto(this LicenseEditViewModel model) => new()
    {
        Id = model.Id, LicenseCategory = model.LicenseCategory, TradeName = model.TradeName,
        ProductName = model.ProductName, ActiveIngredients = model.ActiveIngredients, DosageForm = model.DosageForm,
        RegistrationNumber = model.RegistrationNumber, IssueDate = model.IssueDate, ExpiryDate = model.ExpiryDate,
        CurrentOwnerCompany = model.CurrentOwnerCompany, AskingPrice = model.AskingPrice,
        CurrentLicenseDocument = model.CurrentLicenseDocument, NewLicenseDocument = model.NewLicenseDocument,
        LicenseStatus = model.LicenseStatus, ProductNames = model.ProductNames
    };

    public static LicenseCreateViewModel ToViewModel(this LicenseCreateDto dto) => new()
    {
        ModelId = dto.ModelId, LicenseCategory = dto.LicenseCategory, TradeName = dto.TradeName,
        ProductName = dto.ProductName, ActiveIngredients = dto.ActiveIngredients, DosageForm = dto.DosageForm,
        RegistrationNumber = dto.RegistrationNumber, IssueDate = dto.IssueDate, ExpiryDate = dto.ExpiryDate,
        CurrentOwnerCompany = dto.CurrentOwnerCompany, AskingPrice = dto.AskingPrice,
        LicenseDocument = dto.LicenseDocument, CachedDocumentFileName = dto.CachedDocumentFileName,
        ProductsNames = dto.ProductsNames
    };

    public static LicenseListViewModel ToViewModel(this LicenseListDto dto) => new()
    {
        Id = dto.Id, LicenseCategory = dto.LicenseCategory, TradeName = dto.TradeName, ProductName = dto.ProductName,
        OwnerUserName = dto.OwnerUserName, RegistrationNumber = dto.RegistrationNumber,
        LicenseStatus = dto.LicenseStatus, AskingPrice = dto.AskingPrice, CreatedAt = dto.CreatedAt
    };

    public static LicenseDetailsViewModel ToViewModel(this LicenseDetailsDto dto) => new()
    {
        Id = dto.Id, LicenseCategory = dto.LicenseCategory, TradeName = dto.TradeName, ProductName = dto.ProductName,
        OwnerUserName = dto.OwnerUserName, ActiveIngredients = dto.ActiveIngredients, DosageForm = dto.DosageForm,
        RegistrationNumber = dto.RegistrationNumber, IssueDate = dto.IssueDate, ExpiryDate = dto.ExpiryDate,
        CurrentOwnerCompany = dto.CurrentOwnerCompany, AskingPrice = dto.AskingPrice,
        LicenseDocument = dto.LicenseDocument, LicenseStatus = dto.LicenseStatus, CreatedAt = dto.CreatedAt
    };

    public static LicenseEditViewModel ToViewModel(this LicenseEditDto dto) => new()
    {
        Id = dto.Id, LicenseCategory = dto.LicenseCategory, TradeName = dto.TradeName, ProductName = dto.ProductName,
        ActiveIngredients = dto.ActiveIngredients, DosageForm = dto.DosageForm, RegistrationNumber = dto.RegistrationNumber,
        IssueDate = dto.IssueDate, ExpiryDate = dto.ExpiryDate, CurrentOwnerCompany = dto.CurrentOwnerCompany,
        AskingPrice = dto.AskingPrice, CurrentLicenseDocument = dto.CurrentLicenseDocument,
        NewLicenseDocument = dto.NewLicenseDocument, LicenseStatus = dto.LicenseStatus, ProductNames = dto.ProductNames
    };

    public static LicenseOwnerViewModel ToViewModel(this LicenseOwnerDto dto) => new()
    {
        UserName = dto.UserName, FullName = dto.FullName, BirthDate = dto.BirthDate, Nationality = dto.Nationality,
        Address = dto.Address, PhoneNumber = dto.PhoneNumber, Email = dto.Email, MemberSince = dto.MemberSince
    };
}
