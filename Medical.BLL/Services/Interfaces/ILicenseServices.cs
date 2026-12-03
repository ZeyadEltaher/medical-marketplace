using Medical.BLL.Results;
using Medical.BLL.DTOs.License;
using Medical.BLL.DTOs.Common;
using Medical.DAL.Identity;

namespace Medical.BLL.Services;

public interface ILicenseServices
{
    Task<Result> RefreshCachedLicenseExpiryAsync(LicenseCreateDto model);
    Task<Result> CacheLicenseAsync(LicenseCreateDto model, string path);
    Task<Result<LicenseCreateDto>> RestoreLicenseAsync(string modelId);
    Task<Result<ProductNamesDto>> GetProductNamesAsync();
    Task<Result<LicenseOwnerDto>> GetLicenseOwnerAsync(string userName);
    Task<Result<List<LicenseListDto>>> GetAllAsync();
    Task<Result<List<LicenseListDto>>> GetPendingLicensesAsync();
    Task<Result<List<LicenseListDto>>> GetApprovedLicensesAsync();
    Task<Result<List<LicenseListDto>>> GetRejectedLicensesAsync();
    Task<Result<LicenseDetailsDto>> GetLicenseDetailsModelAsync(string licenseId, string? userId = null, bool isAdmin = false);
    Task<Result<LicenseEditDto>> GetLicenseEditModelAsync(string licenseId, string? userId = null, bool isAdmin = false);
    Task<Result> CreateAsync(LicenseCreateDto model, string ownerId, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(LicenseEditDto model, string licenseId, string userId, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(string licenseId, string userId, CancellationToken cancellationToken);
    Task<Result> ApproveLicenseAsync(string licenseId, CancellationToken cancellationToken);
    Task<Result> RejectLicenseAsync(string licenseId, CancellationToken cancellationToken);
}