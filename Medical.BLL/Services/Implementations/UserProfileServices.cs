using Medical.DAL.Identity;
using Medical.DAL.Repository;
using Medical.DAL.Entities;
using Medical.DAL.Context;
using Medical.BLL.Mappers;
using Medical.BLL.DTOs.UserProfile;
using Medical.BLL.DTOs.Common;
using Medical.BLL.Results;
using Microsoft.AspNetCore.Identity;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Medical.BLL.DTOs.License;
using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;

namespace Medical.BLL.Services
{
    public class UserProfileServices : IUserProfileServices
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILicenseRepository _licenseRepo;
        private readonly IUserProfileRepository _userProfileRepo;
        private readonly ILockProvider _lockProvider;
        public UserProfileServices(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILicenseRepository licenseRepo,
            IUserProfileRepository userProfileRepo,
            ILockProvider lockProvider
        ){
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _licenseRepo = licenseRepo;
            _userProfileRepo = userProfileRepo;
            _lockProvider = lockProvider;
        }
        
        public async Task<Result<ProfileEditDto>> GetProfileEditModelAsync(string userId)
        {
            UserProfile? profile = await _userProfileRepo.GetWithUserByUserIdAsync(userId);

            if (profile == null) 
            {
                return Result<ProfileEditDto>.Failure("Profile wasn't found.");
            }

            return Result<ProfileEditDto>.Success(profile.ToProfileEditDto());
        }

        public async Task<Result<ProfileDetailsDto>> GetProfileDetailsModelAsync(string userId)
        {
            UserProfile? profile = await _userProfileRepo.GetWithUserByUserIdAsync(userId);

            if (profile == null) 
            {
                return Result<ProfileDetailsDto>.Failure("Profile wasn't found.");
            }

            return Result<ProfileDetailsDto>.Success(profile.ToProfileDetailsDto());
        }

        public async Task<Result<List<LicenseListDto>>> GetUserLicensesAsync(string userId)
        {
            List<License> licenses = await _licenseRepo.GetByOwnerIdAsync(userId);
            
            List<LicenseListDto> models = new List<LicenseListDto>();
            
            foreach (License license in licenses)
            {
                LicenseListDto model = license.ToLicenseListDto();
                models.Add(model);
            }

            return Result<List<LicenseListDto>>.Success(models);
        }

        public async Task<Result<BooleanResultDto>> CheckCompletionByUserIdAsync(string userId)
        {
            UserProfile? userProfile = await _userProfileRepo.GetByUserIdAsync(userId);
            return Result<BooleanResultDto>.Success(new BooleanResultDto { Value = userProfile?.IsCompleted ?? false });
        }

        public async Task<Result<BooleanResultDto>> CheckCompletionByEmailAsync(string email)
        {
            UserProfile? userProfile = await _userProfileRepo.GetByEmailAsync(email);
            return Result<BooleanResultDto>.Success(new BooleanResultDto { Value = userProfile?.IsCompleted ?? false });
        }

        public async Task<Result> UpdateAsync(string userId, ProfileEditDto model, CancellationToken cancellationToken)
        {
            await using var userLock = await _lockProvider.TryAcquireAsync(
                $"user:id:{userId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(30),
                cancellationToken);

            if (userLock is null)
                return Result.Failure(string.Empty, "Another update is currently in progress. Please try again.");

            ApplicationUser? user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return Result.Failure(string.Empty, "Operation was failed. Please try again later.");
            }
            
            int entries;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
                try
                {
                    IdentityResult setResult = await _userManager.SetUserNameAsync(user, model.UserName);
                    if (!setResult.Succeeded)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return Result.Failure(string.Empty, "Operation was failed. Please try again later.");
                    }

                    UserProfile? existingProfile = await _userProfileRepo.GetByUserIdAsync(userId);
                    if (existingProfile == null) // user doesn't have profile
                    {
                        UserProfile newProfile = model.ToUserProfile(userId);
                        entries = await _userProfileRepo.CreateAsync(newProfile);
                    } 
                    else // user already has profile
                    {   
                        model.MapExistingUserProfile(existingProfile);
                        entries = await _userProfileRepo.UpdateAsync(existingProfile);
                    }

                    if (entries == 0) // Create or update profile did not succeed
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return Result.Failure(string.Empty, "Operation was failed. Please try again later.");
                    }

                    await transaction.CommitAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return Result.Failure(string.Empty, "An unexpected error occurred. Please try again later.");
                }
        
                await _signInManager.RefreshSignInAsync(user);
                return Result.Success();
            });
        }

        public async Task<Result<BooleanResultDto>> IsLicenseOwnerAsync(string licenseId, string ownerId)
        {
            return Result<BooleanResultDto>.Success(new BooleanResultDto { Value = await _licenseRepo.LicenseExistsForUserAsync(licenseId, ownerId) });
        }
    }
}