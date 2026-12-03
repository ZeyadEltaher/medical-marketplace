using System.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Medical.DAL.Repository;
using Medical.DAL.Identity;
using Medical.DAL.Entities;
using Medical.DAL.Context;
using Medical.BLL.Helpers;
using Medical.BLL.Mappers;
using Medical.BLL.DTOs.Account;
using Medical.BLL.DTOs.Common;
using Medical.BLL.Results;
using Medical.BLL.Infrastructure.Lock.Constants;
using Medical.BLL.Infrastructure.Lock.Interfaces;


namespace Medical.BLL.Services.Implementations
{
    public class AccountServices : IAccountServices
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        private readonly IUserProfileRepository _userProfileRepo;
        private readonly ILockProvider _lockProvider;
        public AccountServices(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IPasswordHasher<ApplicationUser> passwordHasher,
            SignInManager<ApplicationUser> signInManager,
            IUserProfileRepository userProfileRepo,
            ILockProvider lockProvider
        ){
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _passwordHasher = passwordHasher;
            _userProfileRepo = userProfileRepo;
            _lockProvider = lockProvider;
        }


        public async Task<Result<RegisterResultDto>> RegisterAsync(RegisterDto model, CancellationToken cancellationToken)
        {
            ApplicationUser? user;
            Dictionary<string, List<string>> errors = new ();
            user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null && user.EmailConfirmed)
            {
                errors[nameof(model.Email)] = new List<string> {"An account with this email already exists. Please sign in instead."};
                return Result<RegisterResultDto>.ValidationFailure(errors);
            }

            if (user == null)
            {
                user = model.ToIdentityUser();

                var strategy = _context.Database.CreateExecutionStrategy();

                return await strategy.ExecuteAsync(async () =>
                {
                    using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
                    try
                    {
                        IdentityResult resultCreateUser = await _userManager.CreateAsync(user);
                        if (!resultCreateUser.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            errors = resultCreateUser.AddErrors();
                            return Result<RegisterResultDto>.ValidationFailure(errors);
                        }

                        IdentityResult resultAddRole = await _userManager.AddToRoleAsync(user, RoleName.User.ToString());
                        if (!resultAddRole.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            errors = resultAddRole.AddErrors();
                            return Result<RegisterResultDto>.ValidationFailure(errors);
                        }

                        await transaction.CommitAsync(cancellationToken);
                        string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                        return Result<RegisterResultDto>.Success(new RegisterResultDto { UserId = user.Id, Token = token });
                    }
                    catch (OperationCanceledException)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        throw;
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        errors[string.Empty] = new List<string> {"An unexpected error occurred. Please try again later."};
                        return Result<RegisterResultDto>.ValidationFailure(errors);
                    }  
                });         
            }

            string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            return Result<RegisterResultDto>.Success(new RegisterResultDto { UserId = user.Id, Token = token });
        }


        public async Task<Result> ConfirmEmailAsync(string userId, string token)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(userId);
            IdentityResult result = await _userManager.ConfirmEmailAsync(user!, token);
            return result.Succeeded ? Result.Success() : Result.Failure(string.Join("; ", result.Errors.Select(error => error.Description)));
        }


        public async Task<Result> LoginAsync(LoginDto model)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(model.Email!);

            if (user == null)
            {
                _passwordHasher.HashPassword(new ApplicationUser(), "DummyPassword123!");
                return Result.Failure(string.Empty, "Invalid email or password.");
            }

            bool IsEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);

            if (!IsEmailConfirmed)
            {
                return Result.Failure(string.Empty, "Invalid email or password.");
            }

            SignInResult result = await _signInManager.PasswordSignInAsync(user, model.Password, isPersistent: model.RememberMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                return Result.Failure(string.Empty, "Too many failed attempts. Please try again later.");
            }

            if (!result.Succeeded)
            {
                return Result.Failure(string.Empty, "Invalid email or password.");
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            return Result.Success();
        }


        public async Task<Result<ExternalLoginDto>> ExternalLoginAsync(string provider, string redirectUrl)
        {
            return Result<ExternalLoginDto>.Success(new ExternalLoginDto { Properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl) });
        }


        public async Task<Result> ExternalLoginCallbackAsync(CancellationToken cancellationToken)
        {
            ExternalLoginInfo info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                return Result.Failure("Error loading external login information.");
            }

            string? email = info.Principal.FindFirstValue(ClaimTypes.Email);
            
            if (string.IsNullOrEmpty(email))
            {
                return Result.Failure("Email claim was not provided by the external login provider.");
            }

            string normalizedEmail = email.Trim().ToUpperInvariant();

            await using var accountLock = await _lockProvider.TryAcquireAsync(
                $"account:email:{normalizedEmail}",
                LockType.Exclusive,
                waitTimeout: TimeSpan.FromSeconds(5),
                leaseTime: TimeSpan.FromSeconds(30),
                cancellationToken);

            if (accountLock is null)
                return Result.Failure("The account is currently being processed. Please try again.");

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
                try
                {
                    ApplicationUser? user = await _userManager.FindByEmailAsync(email);

                    SignInResult signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

                    // (login exists) => (user exists && email confirmed)
                    if (signInResult.Succeeded) 
                    {
                        user!.LastLoginAt = DateTime.UtcNow;
                        IdentityResult updateLastLoginResult = await _userManager.UpdateAsync(user);
                        if (!updateLastLoginResult.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            return Result.Failure($"Failed to confirm email {user.Email}.");
                        }
                        await transaction.CommitAsync(cancellationToken); // early return
                        return Result.Success();
                    }

                    // (login not exists) => because of (user not exists)
                    if (user == null)
                    {
                        user = new ApplicationUser { UserName=email!.GenerateTempUserName() , Email=email , EmailConfirmed=true };

                        IdentityResult createUserResult = await _userManager.CreateAsync(user);
                        if (!createUserResult.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            return Result.Failure($"Failed to create an account from {info.LoginProvider}."); 
                        }

                        IdentityResult addRoleResult = await _userManager.AddToRoleAsync(user, RoleName.User.ToString());
                        if (!addRoleResult.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            return Result.Failure("Falied to assign role to the account.");
                        }

                        UserProfile newProfile = new UserProfile { UserId = user.Id } ;
                        await _userProfileRepo.CreateAsync(newProfile);
                    }

                    // (login not exists) => because of (email not confirmed)
                    if (!user.EmailConfirmed)
                    {
                        user.EmailConfirmed = true;
                        IdentityResult confirmEmailResult = await _userManager.UpdateAsync(user);
                        if (!confirmEmailResult.Succeeded)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);
                            return Result.Failure($"Failed to confirm email {user.Email}.");
                        }
                    }

                    // shared logic (between the 2 cases - where login not exist) - (add login & sign in)
                    IdentityResult addLoginResult = await _userManager.AddLoginAsync(user, info);
                    if (!addLoginResult.Succeeded)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        return Result.Failure($"Failed to add login from {info.LoginProvider}.");
                    }
                    await transaction.CommitAsync(cancellationToken);
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return Result.Success();
                }
                
                catch (OperationCanceledException)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }

                catch (Exception)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return Result.Failure("An unexpected error occurred. Please try again later.");
                }
            });
        }


        public async Task<Result> LogoutAsync(ClaimsPrincipal User)
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
            }
            return Result.Success();
        }
        

        public async Task<Result<BooleanResultDto>> HasPasswordAsync(string id)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(id);
            return Result<BooleanResultDto>.Success(new BooleanResultDto { Value = await _userManager.HasPasswordAsync(user!) });
        }       


        public async Task<Result> AddPasswordAsync(string id, AddPasswordDto model)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(id);
            IdentityResult result = await _userManager.AddPasswordAsync(user!, model.NewPassword);
            return result.Succeeded ? Result.Success() : Result.Failure(string.Join("; ", result.Errors.Select(error => error.Description)));
        }


        public async Task<Result> ChangePasswordAsync(string id, ChangePasswordDto model)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(id);

            if (user is null)
            { 
                return Result.Failure(string.Empty, "No such an account");
            }

            IdentityResult result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword!, model.NewPassword!);

            if (!result.Succeeded)
            {
                string firstErrorCode = result.Errors.First().Code;
                string firstErrorDescription = result.Errors.First().Description;
                if (firstErrorCode == "PasswordMismatch")
                {
                    return Result.Failure(nameof(model.CurrentPassword), firstErrorDescription);
                }
                return Result.Failure(nameof(model.NewPassword), firstErrorDescription);
            }
            
            await _signInManager.RefreshSignInAsync(user);
            return Result.Success();
        }
    }
}
