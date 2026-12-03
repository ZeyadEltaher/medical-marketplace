using Medical.BLL.DTOs.AdminDashboard;
using Medical.DAL.Identity;

namespace Medical.BLL.Mappers
{
    public static class AdminDashboardMapper
    {
        public static UserListDto ToUserListDto(this ApplicationUser user)
        {
            if (user is null) return null!;

            return new UserListDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                FullName = user.Profile is null ? string.Empty : user.Profile.FirstName + ' ' + user.Profile.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailConfirmed = user.EmailConfirmed,
                IsPhoneConfirmed = user.PhoneNumberConfirmed,
                IsProfileCompleted = user.Profile?.IsCompleted ?? false,
                CreatedAt = user.Profile?.CreatedAt ?? default
            };
        }

        public static UserDetailsDto ToUserDetailsDto(this ApplicationUser user)
        {
            if (user is null) return null!;

            return new UserDetailsDto
            {
                // Account
                Id = user.Id,
                Email = user.Email,
                UserName = user.UserName!,
                PhoneNumber = user.PhoneNumber,

                // Personal
                FullName = user.Profile.FirstName + ' ' + user.Profile.LastName,
                BirthDate = user.Profile.BirthDate,
                Nationality = user.Profile.Nationality,
                Address = user.Profile.Address,

                // Verification
                IsEmailConfirmed = user.EmailConfirmed,
                IsPhoneConfirmed = user.PhoneNumberConfirmed,
                IsProfileCompleted = user.Profile.IsCompleted,

                // Account Metadata
                CreatedAt = user.Profile.CreatedAt,
                LastLoginAt = user.LastLoginAt,
            };
        }
    }
}
