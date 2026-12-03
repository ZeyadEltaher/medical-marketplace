using Medical.BLL.DTOs.AdminDashboard;
using Medical.PL.ViewModels.AdminDashboard;

namespace Medical.PL.Mappers;

public static class AdminDashboardMapper
{
    public static UserListViewModel ToViewModel(this UserListDto dto) => new()
    {
        Id = dto.Id, UserName = dto.UserName, FullName = dto.FullName, Email = dto.Email,
        PhoneNumber = dto.PhoneNumber, IsEmailConfirmed = dto.IsEmailConfirmed,
        IsPhoneConfirmed = dto.IsPhoneConfirmed, IsProfileCompleted = dto.IsProfileCompleted, CreatedAt = dto.CreatedAt
    };

    public static UserDetailsViewModel ToViewModel(this UserDetailsDto dto) => new()
    {
        Id = dto.Id, UserName = dto.UserName, Email = dto.Email, PhoneNumber = dto.PhoneNumber,
        FullName = dto.FullName, BirthDate = dto.BirthDate, Nationality = dto.Nationality, Address = dto.Address,
        IsEmailConfirmed = dto.IsEmailConfirmed, IsPhoneConfirmed = dto.IsPhoneConfirmed,
        IsProfileCompleted = dto.IsProfileCompleted, CreatedAt = dto.CreatedAt, LastLoginAt = dto.LastLoginAt,
        TotalLicenses = dto.TotalLicenses, PendingLicenses = dto.PendingLicenses,
        ApprovedLicenses = dto.ApprovedLicenses, RejectedLicenses = dto.RejectedLicenses
    };
}
