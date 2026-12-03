using Medical.BLL.Results;
using Medical.BLL.DTOs.AdminDashboard;

namespace Medical.BLL.Services.Interfaces
{
    public interface IAdminDashboradServices
    {
        Task<List<UserListDto>> ListUsersAsync();
        Task<Result<UserDetailsDto>> GetUserDetailsModelAsync(string userId);
    }
}