using Medical.BLL.Results;
using Medical.BLL.DTOs.UserProfile;
using Medical.BLL.DTOs.License;

namespace Medical.BLL.Services;

public interface IUserProfileServices
{
    Task<ProfileEditDto?> GetProfileEditModelAsync(string userId);
    Task<ProfileDetailsDto?> GetProfileDetailsModelAsync(string userId);
    Task<bool> CheckCompletionByUserIdAsync(string userId);
    Task<bool> CheckCompletionByEmailAsync(string userId);
    Task<List<LicenseListDto>> GetUserLicensesAsync(string userId);
    Task<Result> UpdateAsync(string userId, ProfileEditDto model, CancellationToken cancellationToken);
    Task<bool> IsLicenseOwnerAsync(string licenseId, string ownerId);
}