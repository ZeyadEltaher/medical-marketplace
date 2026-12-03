using Medical.BLL.DTOs.UserProfile;
using Medical.PL.ViewModels.UserProfile;

namespace Medical.PL.Mappers;

public static class UserProfileMapper
{
    public static ProfileEditDto ToDto(this ProfileEditViewModel model) => new()
    {
        UserName = model.UserName, FirstName = model.FirstName, LastName = model.LastName,
        BirthDate = model.BirthDate, Nationality = model.Nationality, Address = model.Address, PhoneNumber = model.PhoneNumber
    };

    public static ProfileEditViewModel ToViewModel(this ProfileEditDto dto) => new()
    {
        UserName = dto.UserName, FirstName = dto.FirstName, LastName = dto.LastName,
        BirthDate = dto.BirthDate, Nationality = dto.Nationality, Address = dto.Address, PhoneNumber = dto.PhoneNumber
    };

    public static ProfileDetailsViewModel ToViewModel(this ProfileDetailsDto dto) => new()
    {
        UserName = dto.UserName, FullName = dto.FullName, BirthDate = dto.BirthDate, Nationality = dto.Nationality,
        Address = dto.Address, PhoneNumber = dto.PhoneNumber, Email = dto.Email, MemberSince = dto.MemberSince,
        IsEmailConfirmed = dto.IsEmailConfirmed, IsPhoneConfirmed = dto.IsPhoneConfirmed
    };
}
