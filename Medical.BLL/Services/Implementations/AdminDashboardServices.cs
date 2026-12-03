using Medical.DAL.Identity;
using Medical.BLL.Mappers;
using Medical.BLL.Services.Interfaces;
using Medical.BLL.DTOs.AdminDashboard;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Medical.BLL.Results;
using Microsoft.Extensions.Logging;
using Medical.BLL.Common;

namespace Medical.BLL.Services.Implementations
{
    public class AdminDashboradServices : IAdminDashboradServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AdminDashboradServices> _logger;

        public AdminDashboradServices(
            UserManager<ApplicationUser> userManager, 
            ILogger<AdminDashboradServices> logger
        ){
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<Result<List<UserListDto>>> ListUsersAsync()
        {
            List<ApplicationUser> users = await _userManager.Users
                .Where(x => x.EmailConfirmed == true)
                .Include(x => x.Profile)
                .ToListAsync();

            List<UserListDto> models = new();
            
            foreach (ApplicationUser user in users) 
            { 
                UserListDto model = user.ToUserListDto(); 
                models.Add(model); 
            }

            return Result<List<UserListDto>>.Success(models); 
        }

        public async Task<Result<UserDetailsDto>> GetUserDetailsModelAsync(string userId)
        {
            try
            {
                ApplicationUser? user = await _userManager.Users
                    .Where(x => x.Id == userId)
                    .Include(x => x.Profile)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return Result<UserDetailsDto>.Failure("User wasn't found.", AdminFailureReason.UserNotFound);
                }

                UserDetailsDto model = user.ToUserDetailsDto();
                return Result<UserDetailsDto>.Success(model);
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving UserId {UserId}",
                    userId
                );

                return Result<UserDetailsDto>.Failure("Something went wrong while retrieving the user. Please try again later.");
            }  
        }
    }
}