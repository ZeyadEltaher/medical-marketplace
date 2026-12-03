namespace Medical.BLL.DTOs.Account
{
    public class ChangePasswordDto
    {        public string? CurrentPassword { get; set; }        public string? NewPassword {  get; set; }        public string? ConfirmPassword { get; set; }
    }
}
