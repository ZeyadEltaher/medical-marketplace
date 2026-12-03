using Medical.BLL.ResultModels.License;
using Medical.BLL.DTOs.License;
using Medical.DAL.Identity;

namespace Medical.BLL.Services;

public interface ILicenseServices
{
    Task<LicenseRefreshCacheExpiryResult> RefreshCachedLicenseExpiryAsync(LicenseCreateDto model);
    Task<LicenseCacheResult> CacheLicenseAsync(LicenseCreateDto model, string path);
    Task<LicenseRestoreResult> RestoreLicenseAsync(string modelId);
    Task<List<string>> GetProductNamesAsync();
    Task<LicenseOwnerDto> GetLicenseOwnerAsync(string userName);
    Task<List<LicenseListDto>> GetAllAsync();
    Task<List<LicenseListDto>> GetPendingLicensesAsync();
    Task<List<LicenseListDto>> GetApprovedLicensesAsync();
    Task<List<LicenseListDto>> GetRejectedLicensesAsync();
    Task<LicenseGetDetailsModelResult> GetLicenseDetailsModelAsync(string licenseId, string? userId = null, bool isAdmin = false);
    Task<LicenseGetEditModelResult> GetLicenseEditModelAsync(string licenseId, string? userId = null, bool isAdmin = false);
    Task<LicenseCreateResult> CreateAsync(LicenseCreateDto model, string ownerId, CancellationToken cancellationToken);
    Task<LicenseEditResult> UpdateAsync(LicenseEditDto model, string licenseId, string userId, CancellationToken cancellationToken);
    Task<LicenseDeleteResult> DeleteAsync(string licenseId, string userId, CancellationToken cancellationToken);
    Task<LicenseApproveResult> ApproveLicenseAsync(string licenseId, CancellationToken cancellationToken);
    Task<LicenseRejectResult> RejectLicenseAsync(string licenseId, CancellationToken cancellationToken);
}