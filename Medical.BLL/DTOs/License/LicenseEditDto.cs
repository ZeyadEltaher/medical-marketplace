using Medical.DAL.Constants;
using Medical.BLL.DTOs.Common;

namespace Medical.BLL.DTOs.License;

public class LicenseEditDto
{
    public string Id { get; set; } = string.Empty;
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

    public string? CurrentLicenseDocument { get; set; }

    public UploadedFileDto? NewLicenseDocument { get; set; }

    public LicenseStatus? LicenseStatus { get; set; }
    
    // Product Names
    public List<string> ProductNames { get; set; } = new();
}