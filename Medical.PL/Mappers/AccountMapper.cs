using Medical.BLL.DTOs.Account;
using Medical.PL.ViewModels.Account;

namespace Medical.PL.Mappers;

public static class AccountMapper
{
    public static RegisterDto ToDto(this RegisterViewModel model) => new() { Email = model.Email };
    public static LoginDto ToDto(this LoginViewModel model) => new() { Email = model.Email, Password = model.Password, RememberMe = model.RememberMe };
    public static AddPasswordDto ToDto(this AddPasswordViewModel model) => new() { NewPassword = model.NewPassword, ConfirmPassword = model.ConfirmPassword };
    public static ChangePasswordDto ToDto(this ChangePasswordViewModel model) => new() { CurrentPassword = model.CurrentPassword, NewPassword = model.NewPassword, ConfirmPassword = model.ConfirmPassword };
}
