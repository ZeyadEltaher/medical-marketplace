using Medical.BLL.ResultModels.AdminDashboardd;
using Medical.BLL.DTOs.AdminDashboard;

namespace Medical.BLL.Services.Interfaces
{
    public interface IAdminDashboradServices
    {
        Task<List<UserListDto>> ListUsersAsync();
        Task<UserGetDetailsModelResult> GetUserDetailsModelAsync(string userId);
    }
}