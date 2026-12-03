namespace Medical.BLL.DTOs.Account
{
    public class AddPasswordDto
    {
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
