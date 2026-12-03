using System.ComponentModel.DataAnnotations;

namespace Medical.BLL.DTOs.Account;

public class RegisterDto
{
    public string UserId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [DataType(DataType.EmailAddress)]
    [GmailAddress(ErrorMessage = "Please enter a valid email.")]
    public string Email { get; set; } = string.Empty;
}
