using Medical.BLL.Results;
using Medical.BLL.DTOs.UserProfile;
using Medical.BLL.DTOs.Common;
using Medical.BLL.DTOs.License;

namespace Medical.BLL.Services;

public interface IUserProfileServices
{
    Task<Result<ProfileEditDto>> GetProfileEditModelAsync(string userId);
    Task<Result<ProfileDetailsDto>> GetProfileDetailsModelAsync(string userId);
    Task<Result<BooleanResultDto>> CheckCompletionByUserIdAsync(string userId);
    Task<Result<BooleanResultDto>> CheckCompletionByEmailAsync(string userId);
    Task<Result<List<LicenseListDto>>> GetUserLicensesAsync(string userId);
    Task<Result> UpdateAsync(string userId, ProfileEditDto model, CancellationToken cancellationToken);
    Task<Result<BooleanResultDto>> IsLicenseOwnerAsync(string licenseId, string ownerId);
}