using Medical.BLL.DTOs.Common;
using Medical.DAL.Constants;

namespace Medical.BLL.DTOs.License;

public class LicenseCreateDto
{
    public string ModelId { get; set; } = null!;
    public LicenseCategory LicenseCategory { get; set; }
    public string TradeName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ActiveIngredients { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public DateOnly IssueDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public string CurrentOwnerCompany { get; set; } = string.Empty;
    public decimal AskingPrice { get; set; }
    public UploadedFileDto? LicenseDocument { get; set; }

    public string? CachedDocumentFileName { get; set; }

    public List<string> ProductsNames { get; set; } = [];

    public bool HasDocument => LicenseDocument is not null || CachedDocumentFileName is not null;

    public void UpdateFileMetaData()
    {
        if (LicenseDocument is null) return;
        CachedDocumentFileName = LicenseDocument.FileName;
    }

    public void RemoveFileMetaData()
    {
        CachedDocumentFileName = null;
    }
}