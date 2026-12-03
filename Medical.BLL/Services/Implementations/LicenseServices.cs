using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Medical.DAL.Repository;
using Medical.DAL.Constants;
using Medical.DAL.Entities;
using Medical.BLL.Mappers;
using Medical.BLL.Helpers;
using Medical.BLL.Common;
using Medical.BLL.DTOs.License;
using Medical.BLL.DTOs.Common;
using Medical.BLL.Results;
using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;
using Medical.BLL.Infrastructure.Cache.Interfaces;
using Medical.BLL.Infrastructure.Files;

namespace Medical.BLL.Services
{
    public class LicenseServices : ILicenseServices
    {
        private readonly IUserProfileRepository _userProfileRepo;
        private readonly ILicenseRepository _licenseRepo;
        private readonly IProductRepository _productRepo;
        private readonly ILogger<LicenseServices> _logger;
        private readonly ILockProvider _lockProvider;
        private readonly IDistributedCache _cache;
        private readonly ILicenseDocumentStorage _documentStorage;
        public LicenseServices(
            IUserProfileRepository userProfileRepo,
            ILicenseRepository licenseRepo,
            IProductRepository productRepo,
            ILogger<LicenseServices> logger,
            ILockProvider lockProvider,
            IDistributedCache cache,
            ILicenseDocumentStorage documentStorage
        ){
            _userProfileRepo = userProfileRepo;
            _licenseRepo = licenseRepo;
            _productRepo = productRepo;
            _logger = logger;
            _lockProvider = lockProvider;
            _cache = cache;
            _documentStorage = documentStorage;
        }
 
        public async Task<Result> CacheLicenseAsync(LicenseCreateDto model, string path)
        {
            model.ModelId ??= Guid.NewGuid().ToString();

            (string modelKey, string documentKey, string returnUrl, TimeSpan expiry) = LicenseDraftKeys.AllKeys(model.ModelId, path);

            if (model.LicenseDocument is not null)
            {
                // New file uploaded: save its metadata on the model and its bytes in Redis.
                byte[] bytes = model.LicenseDocument.Content;
                await _cache.StringSetBytesAsync(documentKey, bytes, expiry);
                model.UpdateFileMetaData();
            }

            // The uploaded file bytes are stored separately, and ProductsNames is reloaded
            // from the database each time, so clear both before caching the model.
            model.LicenseDocument = null; 
            model.ProductsNames = [];

            // Always re-save the form data (other fields may have changed),
            bool cacheSucceeded = await _cache.StringSetAsync(modelKey, model, expiry);
            if (!cacheSucceeded)
            {
                return Result.Failure(string.Empty, "Something went wrong while saving your license form. Please try again.");
            }

            // Then refresh the file's expiry so both entries expire together.
            bool refreshSucceeded = await _cache.KeyExpireAsync(documentKey, expiry);
            if (!refreshSucceeded)
            {
                return Result.Failure(nameof(model.CachedDocumentFileName), "Something went wrong while saving the license document. Please try again.");
            }

            return Result.Success(returnUrl: returnUrl, modelId: model.ModelId);
        }

        public async Task<Result> RefreshCachedLicenseExpiryAsync(LicenseCreateDto model)
        {
            TimeSpan expiry = LicenseDraftKeys.Expiry();
            string documentKey = LicenseDraftKeys.Document(model.ModelId);
            byte[]? documentBytes = await _cache.StringGetBytesAsync(documentKey);
            
            // Missing means it expired (10 minutes),
            // It cannot mean that the file was never uploaded,
            // Because this method is never executed unless (LicenseDocumnet is null && CachedDocumentFileName is not null).
            CachedDocumentStatus status = model.CheckCachedDocumentStatus(documentBytes);

            if (status == CachedDocumentStatus.Expired)
            {
                model.RemoveFileMetaData();
                return Result.Failure(nameof(model.CachedDocumentFileName), "The previously uploaded document has expired. Please upload it again.", LicenseFailureReason.InvalidModel);
            }

            // status == CachedDocumentStatus.Exists
            await _cache.KeyExpireAsync(documentKey, expiry);
            return Result.Success();
        }

        public async Task<Result<LicenseCreateDto>> RestoreLicenseAsync(string modelId)
        {
            string modelKey = LicenseDraftKeys.Model(modelId);
            LicenseCreateDto? model = await _cache.StringGetAsync<LicenseCreateDto>(modelKey);
            return Result<LicenseCreateDto>.Success(model ?? new());
        }

        public async Task<Result<ProductNamesDto>> GetProductNamesAsync()
        {
            return Result<ProductNamesDto>.Success(new ProductNamesDto { Names = await _productRepo.GetAllNamesAsync() });
        }

        public async Task<Result<LicenseOwnerDto>> GetLicenseOwnerAsync(string licenseId)
        {
            License? license = await _licenseRepo.GetByIdAsync(licenseId);

            if (license == null)
            {
                return Result<LicenseOwnerDto>.Failure("License owner wasn't found.");
            }

            UserProfile? profile = await _userProfileRepo.GetByUserIdAsync(license.OwnerId);

            if (profile == null)
            {
                return Result<LicenseOwnerDto>.Failure("License owner wasn't found."); 
            }

            return Result<LicenseOwnerDto>.Success(profile.ToLicenseOwnerDto());
        }

        public async Task<Result<List<LicenseListDto>>> GetAllAsync()
        {
            List<License> licenses = await _licenseRepo.GetAllAsync();

            List<LicenseListDto> models = new();

            foreach (License license in licenses)
            {
                LicenseListDto model = license.ToLicenseListDto();
                models.Add(model);
            }

            return Result<List<LicenseListDto>>.Success(models);
        }

        public async Task<Result<List<LicenseListDto>>> GetPendingLicensesAsync()
        {
            List<License> licenses = await _licenseRepo.GetPendingAsync();

            List<LicenseListDto> models = new();

            foreach (License license in licenses)
            {
                LicenseListDto model = license.ToLicenseListDto();
                models.Add(model);
            }

            return Result<List<LicenseListDto>>.Success(models);
        }

        public async Task<Result<List<LicenseListDto>>> GetApprovedLicensesAsync()
        {
            List<License> licenses = await _licenseRepo.GetApprovedAsync();

            List<LicenseListDto> models = new();

            foreach (License license in licenses)
            {
                LicenseListDto model = license.ToLicenseListDto();
                models.Add(model);
            }

            return Result<List<LicenseListDto>>.Success(models);
        }

        public async Task<Result<List<LicenseListDto>>> GetRejectedLicensesAsync()
        {
            List<License> licenses = await _licenseRepo.GetRejectedAsync();

            List<LicenseListDto> models = new();

            foreach (License license in licenses)
            {
                LicenseListDto model = license.ToLicenseListDto();
                models.Add(model);
            }

            return Result<List<LicenseListDto>>.Success(models);
        }

        public async Task<Result<LicenseDetailsDto>> GetLicenseDetailsModelAsync(string licenseId, string? userId = null, bool isAdmin = false)
        {
            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license == null)
                {
                    return Result<LicenseDetailsDto>.Failure("License wasn't found", LicenseFailureReason.LicenseNotFound);
                }

                bool isOwner = license.OwnerId == userId;
                if (!isOwner && !isAdmin)
                {
                    return Result<LicenseDetailsDto>.Failure("You don't have the right to edit this license", LicenseFailureReason.Unauthorized);
                } 

                LicenseDetailsDto model = license.ToLicenseDetailsDto();
                return Result<LicenseDetailsDto>.Success(model);
            }
            
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating LicenseId {LicenseId}", licenseId);
                return Result<LicenseDetailsDto>.Failure("Something went wrong while retrieving the license. Please try again later.");
            }        
        }

        public async Task<Result<LicenseEditDto>> GetLicenseEditModelAsync(string licenseId, string? userId = null, bool isAdmin = false)
        {
            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license == null)
                {
                    return Result<LicenseEditDto>.Failure("License wasn't found", LicenseFailureReason.LicenseNotFound);
                }

                bool isOwner = license.OwnerId == userId;
                if (!isOwner && !isAdmin)
                {
                    return Result<LicenseEditDto>.Failure("You don't have the right to see this license", LicenseFailureReason.Unauthorized);
                } 

                List<string> productNames = await _productRepo.GetAllNamesAsync();
                LicenseEditDto model = license.ToLicenseEditDto(productNames);
                return Result<LicenseEditDto>.Success(model);      
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating LicenseId {LicenseId}", licenseId);
                return Result<LicenseEditDto>.Failure("Something went wrong while retrieving the license. Please try again later.");
            }     
        }

        public async Task<Result> CreateAsync(LicenseCreateDto model, string ownerId, CancellationToken cancellationToken)
        {
            await using var userLock = await _lockProvider.TryAcquireAsync(
                $"license:user:{ownerId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(30),
                cancellationToken);

            if (userLock is null)
                return Result.Failure("Another license creation is currently in progress. Please wait.");

            string? fileName = null;

            try
            {
                // Step 1: the product is identified by name from the form, so verify it exists.
                string productName = model.ProductName;
                string? productId = await _productRepo.GetIdByNameAsync(productName);
                if (productId == null)
                {
                    return Result.Failure(nameof(model.ProductName), "The selected product wasn't found.", LicenseFailureReason.InvalidModel);
                }

                // Step 2: the enum is bound from user input, so it may hold an undefined value.
                bool isValidCategory = Enum.IsDefined(model.LicenseCategory);
                if (!isValidCategory)
                {
                    return Result.Failure(nameof(model.LicenseCategory), "The selected category wasn't found.", LicenseFailureReason.InvalidModel);
                }

                // We cannot just remove the (if - else) and only use a single (if),
                // Since in such a design of a single if, both path could be executed,
                // This means that if the user was having a cached license then he uploaded a new file.
                // The code will go inside the (if) to write the new file, then get out of (if) to write the cached one. 
                //
                // In fact, this would be a good choice only if the model state prevents a state,
                // Where both properties are not null (LicenseDocument is not null & CachedDocumentFileName is not null),
                // but this will prevent the user from uploading a new file, as long as he had a cached one.

                // Step 3.1 - A new file was posted in this request, so validate and save it.
                if (model.LicenseDocument is not null)
                {
                    fileName = await _documentStorage.WriteFileAsync(model.LicenseDocument);
                }

                // Step 3.2 - No new file, so use the one cached in Redis (uploaded before the redirect).
                else
                {
                    // Once we got into this block of code, it means that the user (must have had a cached document),
                    // Since there is a validation in the model that requires at least to achieve 1 of the 2:
                    // 1. Either the user decided to upload a new one (LicenseDocument is not null)
                    // 2. Or he stick to the cached one (CachedDocumentFileName is not null)
                    //
                    // And it is obvious that the first one was not the case (if), 
                    // That's why we are now in the (else).
                    //
                    // Notice we are sure that the user was already having a cached license,
                    // But we are not suer that this cached license is still alive.

                    string documentKey = LicenseDraftKeys.Document(model.ModelId!);
                    byte[]? documentBytes = await _cache.StringGetBytesAsync(documentKey);

                    // Missing means it expired (10 minutes).
                    // It cannot mean that the file was never uploaded,
                    // Because this method is never executed unless:
                    // 1. (LicenseDocumnet is null) guaranteed from skipping the (if) block &&
                    // 2. (CachedDocumentFileName is not null) guaranteed from the model state validation.
                    CachedDocumentStatus status = model.CheckCachedDocumentStatus(documentBytes);

                    if (status == CachedDocumentStatus.Expired)
                    {
                        model.RemoveFileMetaData();
                        return Result.Failure(nameof(model.CachedDocumentFileName), "The previously uploaded document has expired. Please upload it again.", LicenseFailureReason.InvalidModel);
                    }

                    // The file name is only used to keep the original extension.
                    fileName = await _documentStorage.WriteBytesAsync(documentBytes!, model.CachedDocumentFileName!);
                }
                
                // Step 4: save the license with the stored file name.
                License license = model.ToLicense(productId, ownerId, fileName);
                int entries = await _licenseRepo.CreateAsync(license);
                if (entries < 1)
                {
                    await _documentStorage.DeleteFileAsync(fileName);
                    return Result.Failure("Something went wrong while creating the license.");
                }

                return Result.Success("License created successfully.", licenseId: license.Id);
            }

            catch (DbUpdateException ex)
            {
                if (fileName is not null)
                {
                    await LicenseDocumentStorage.DeleteFileAsync(fileName);
                }
                _logger.LogError(ex, "Database error while creating License for UserId {UserId}", ownerId);
                return Result.Failure("Something went wrong while creating the license. Please try again later.");
            }
        }

        public async Task<Result> UpdateAsync(LicenseEditDto model, string licenseId, string userId, CancellationToken cancellationToken)
        {
            await using var licenseLock = await _lockProvider.TryAcquireAsync(
                $"license:id:{licenseId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(30),
                cancellationToken);

            if (licenseLock is null)
                return Result.Failure("This license is currently being updated. Please try again.");

            string? oldFileName = null;
            string? newFileName = null;

            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license is null)
                {
                    return Result.Failure("License wasn't found.", LicenseFailureReason.LicenseNotFound);
                }
                
                bool isOwner = license.OwnerId == userId;
                if (!isOwner)
                {
                    return Result.Failure("You don't have the right to update this license", LicenseFailureReason.Unauthorized);
                } 

                string? productId = await _productRepo.GetIdByNameAsync(model.ProductName);
                if (productId is null)
                {
                    return Result.Failure(nameof(model.ProductName) ,"The selected product wasn't found.", LicenseFailureReason.InvalidModel);
                }

                bool isValidCategory = Enum.IsDefined(model.LicenseCategory);
                if (!isValidCategory)
                {
                    return Result.Failure(nameof(model.LicenseCategory), "The selected category wasn't found.", LicenseFailureReason.InvalidModel);
                }

                if (model.NewLicenseDocument is not null)
                {
                    oldFileName = license.LicenseDocument;
                    newFileName = await LicenseDocumentStorage.WriteFileAsync(model.NewLicenseDocument);
                }

                license.MapExistingLicense(model, productId, newFileName);
                int entries = await _licenseRepo.UpdateAsync(license);
                if (entries < 1)
                {
                    if (newFileName is not null)
                    {
                        await LicenseDocumentStorage.DeleteFileAsync(newFileName);
                    }
                    return Result.Failure("Something happened while updating the license. Please try again later.");
                }

                if (newFileName is not null)
                {
                    await LicenseDocumentStorage.DeleteFileAsync(oldFileName!); 
                }

                return Result.Success("License updated successfully. It has been submitted for admin review.");
            }

            catch (DbUpdateException ex)
            {
                if (newFileName is not null)
                {
                    await LicenseDocumentStorage.DeleteFileAsync(newFileName);
                }
     
                _logger.LogError(ex, "Database error while updating LicenseId {LicenseId}", licenseId);
                return Result.Failure("Something went wrong while updating the license. Please try again later.");
            }
        }

        public async Task<Result> DeleteAsync(string licenseId, string userId, CancellationToken cancellationToken)
        {
            await using var licenseLock = await _lockProvider.TryAcquireAsync(
                $"license:id:{licenseId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(15),
                cancellationToken);

            if (licenseLock is null)
                return Result.Failure("This license is currently being processed. Please try again.");

            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license is null)
                {
                    return Result.Failure("License wasn't found.", LicenseFailureReason.LicenseNotFound);
                }

                bool isOwner = license.OwnerId == userId;
                if (!isOwner)
                {
                    return Result.Failure("You don't have the right to delete this license.", LicenseFailureReason.Unauthorized);
                }

                int entries = await _licenseRepo.DeleteByIdAsync(license);
                if (entries < 1)
                {
                    return Result.Failure("Something happened while deleting the license. Please try again later.");
                }

                return Result.Success("License deleted successfully.");
            }

            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while deleting LicenseId {LicenseId}", licenseId);
                return Result.Failure("Something went wrong while deleting the license. Please try again later.");
            }
        }

        public async Task<Result> ApproveLicenseAsync(string licenseId, CancellationToken cancellationToken)
        {
            await using var licenseLock = await _lockProvider.TryAcquireAsync(
                $"license:id:{licenseId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(15),
                cancellationToken);

            if (licenseLock is null)
                return Result.Failure("This license status is currently being updated. Please try again.");

            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license is null)
                {
                    return Result.Failure("License wasn't found.", LicenseFailureReason.LicenseNotFound);
                }

                bool isPending = license.LicenseStatus == LicenseStatus.Pending;
                if (!isPending)
                {
                    return Result.Failure("This license is not pending.", LicenseFailureReason.LicenseNotPending);
                }

                int entries = await _licenseRepo.ApproveAsync(license);
                if (entries < 1)
                {
                    return Result.Failure("Something happened while approving the license. Please try again later.");
                }

                return Result.Success("License approved successfully.");
            }
            
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while approving LicenseId {LicenseId}", licenseId);
                return Result.Failure("Something went wrong while approving the license. Please try again later.");
            }
        }

        public async Task<Result> RejectLicenseAsync(string licenseId, CancellationToken cancellationToken)
        {
            await using var licenseLock = await _lockProvider.TryAcquireAsync(
                $"license:id:{licenseId}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(15),
                cancellationToken);

            if (licenseLock is null)
                return Result.Failure("This license status is currently being updated. Please try again.");

            try
            {
                License? license = await _licenseRepo.GetByIdAsync(licenseId);
                if (license is null)
                {
                    return Result.Failure("License wasn't found.", LicenseFailureReason.LicenseNotFound);
                }

                bool isPending = license.LicenseStatus == DAL.Constants.LicenseStatus.Pending;
                if (!isPending)
                {
                    return Result.Failure("This license is not pending.", LicenseFailureReason.LicenseNotPending);
                }

                int entries = await _licenseRepo.RejectAsync(license);
                if (entries < 1)
                {
                    return Result.Failure("Something happened while rejecting the license. Please try again later.");
                }

                return Result.Success("License rejected successfully.");
            }

            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while rejecting LicenseId {LicenseId}", licenseId);
                return Result.Failure("Something went wrong while rejecting the license. Please try again later.");
            }
        }
    }
}

