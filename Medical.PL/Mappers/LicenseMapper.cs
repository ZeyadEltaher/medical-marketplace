using Medical.BLL.DTOs.Common;
using Medical.BLL.DTOs.License;
using Medical.PL.ViewModels.License;
using Microsoft.AspNetCore.Http;

namespace Medical.PL.Mappers;

public static class LicenseMapper
{
    public static async Task<LicenseCreateDto> ToDtoAsync(this LicenseCreateViewModel model) => new()
    {
        ModelId = model.ModelId, LicenseCategory = model.LicenseCategory, TradeName = model.TradeName,
        ProductName = model.ProductName, ActiveIngredients = model.ActiveIngredients, DosageForm = model.DosageForm,
        RegistrationNumber = model.RegistrationNumber, IssueDate = model.IssueDate, ExpiryDate = model.ExpiryDate,
        CurrentOwnerCompany = model.CurrentOwnerCompany, AskingPrice = model.AskingPrice,
        LicenseDocument = await ToUploadedFileAsync(model.LicenseDocument),
        CachedDocumentFileName = model.CachedDocumentFileName, ProductsNames = model.ProductsNames
    };

    public static void ApplyTo(this LicenseCreateDto dto, LicenseCreateViewModel model)
    {
        model.ModelId = dto.ModelId;
        model.CachedDocumentFileName = dto.CachedDocumentFileName;
        model.ProductsNames = dto.ProductsNames;
    }

    public static async Task<LicenseEditDto> ToDtoAsync(this LicenseEditViewModel model) => new()
    {
        Id = model.Id, LicenseCategory = model.LicenseCategory, TradeName = model.TradeName,
        ProductName = model.ProductName, ActiveIngredients = model.ActiveIngredients, DosageForm = model.DosageForm,
        RegistrationNumber = model.RegistrationNumber, IssueDate = model.IssueDate, ExpiryDate = model.ExpiryDate,
        CurrentOwnerCompany = model.CurrentOwnerCompany, AskingPrice = model.AskingPrice,
        CurrentLicenseDocument = model.CurrentLicenseDocument,
        NewLicenseDocument = await ToUploadedFileAsync(model.NewLicenseDocument),
        LicenseStatus = model.LicenseStatus, ProductNames = model.ProductNames
    };

    private static async Task<UploadedFileDto?> ToUploadedFileAsync(IFormFile? file)
    {
        if (file is null)
            return null;

        await using var stream = new MemoryStream();
        await file.CopyToAsync(stream);

        return new UploadedFileDto
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            Content = stream.ToArray()
        };
    }

    public static LicenseCreateViewModel ToViewModel(this LicenseCreateDto dto) => new()
    {
        ModelId = dto.ModelId, LicenseCategory = dto.LicenseCategory, TradeName = dto.TradeName,
        ProductName = dto.ProductName, ActiveIngredients = dto.ActiveIngredients, DosageForm = dto.DosageForm,
        RegistrationNumber = dto.RegistrationNumber, IssueDate = dto.IssueDate, ExpiryDate = dto.ExpiryDate,
        CurrentOwnerCompany = dto.CurrentOwnerCompany, AskingPrice = dto.AskingPrice,
        CachedDocumentFileName = dto.CachedDocumentFileName, ProductsNames = dto.ProductsNames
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
        LicenseStatus = dto.LicenseStatus, ProductNames = dto.ProductNames
    };

    public static LicenseOwnerViewModel ToViewModel(this LicenseOwnerDto dto) => new()
    {
        UserName = dto.UserName, FullName = dto.FullName, BirthDate = dto.BirthDate, Nationality = dto.Nationality,
        Address = dto.Address, PhoneNumber = dto.PhoneNumber, Email = dto.Email, MemberSince = dto.MemberSince
    };
}
