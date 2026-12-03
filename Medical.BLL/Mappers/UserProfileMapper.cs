using Medical.DAL.Entities;
using Medical.BLL.DTOs.UserProfile;

namespace Medical.BLL.Mappers
{
    public static class UserProfileMapper
    {
        public static ProfileEditDto ToProfileEditDto(this UserProfile profile)
        {
            return new ProfileEditDto
            {
                UserName = profile.User.UserName!,
                FirstName = profile.FirstName!,
                LastName = profile.LastName!,
                BirthDate = profile.BirthDate,
                Nationality = profile.Nationality!,
                Address = profile.Address,
                PhoneNumber = profile.PhoneNumber,
            };
        }

        public static ProfileDetailsDto ToProfileDetailsDto(this UserProfile profile)
        {
            return new ProfileDetailsDto
            {
                UserName = profile.User.UserName!,
                FullName = profile.FirstName + ' ' + profile.LastName,
                BirthDate = profile.BirthDate,
                Nationality = profile.Nationality!,
                Address = profile.Address,
                Email = profile.User.Email!,
                PhoneNumber = profile.PhoneNumber,
                MemberSince = profile.CreatedAt,
                IsEmailConfirmed = profile.User.EmailConfirmed,
                IsPhoneConfirmed = profile.User.PhoneNumberConfirmed
            };
        }

        public static UserProfile ToUserProfile(this ProfileEditDto model, string userId)
        {
            return new UserProfile
            {
                UserId = userId,
                FirstName = model.FirstName!,
                LastName = model.LastName!,
                BirthDate = model.BirthDate,
                Nationality = model.Nationality,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                IsCompleted = true,
            };
        }

        public static void MapExistingUserProfile(this ProfileEditDto model, UserProfile profile)
        {
            profile.FirstName = model.FirstName!;
            profile.LastName = model.LastName!;
            profile.BirthDate = model.BirthDate;
            profile.Nationality = model.Nationality;
            profile.Address = model.Address;
            profile.PhoneNumber = model.PhoneNumber;
            profile.IsCompleted = true;
        }
    }
}