using System.ComponentModel.DataAnnotations;

namespace Medical.BLL.DTOs.Account
{
    public class ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        [GmailAddress(ErrorMessage = "Please enter a valid email.")]
        public string? Email { get; set; }
    }
}
