using System.ComponentModel.DataAnnotations;

namespace Medical.BLL.DTOs.Account
{
    public class RegisterDto
    {
        public string UserId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

        //
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        [GmailAddress(ErrorMessage = "Please enter a valid email.")]
        public string Email { get; set; } = string.Empty;

        // [Required]
        // [DataType(DataType.Password)]
        // public string Password { get; set; } = string.Empty;

        // [Required]
        // [DataType(DataType.Password)]
        // [Compare(nameof(Password), ErrorMessage = "Passwords don't match.")]
        // public string ConfirmPassword { get; set; } = string.Empty;
    }
}
