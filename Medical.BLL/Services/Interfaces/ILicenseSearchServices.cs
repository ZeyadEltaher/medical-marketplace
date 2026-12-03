using Medical.BLL.DTOs.Search;
using Medical.BLL.Results;

namespace Medical.BLL.Services;

public interface IMarketplaceSearchServices
{
    Task<Result<LicenseSearchResponseDto>> SearchAsync(LicenseSearchRequestDto request, CancellationToken cancellationToken = default);
}

public interface IAdminLicenseSearchServices
{
    Task<Result<LicenseSearchResponseDto>> SearchAsync(LicenseSearchRequestDto request, CancellationToken cancellationToken = default);
}
