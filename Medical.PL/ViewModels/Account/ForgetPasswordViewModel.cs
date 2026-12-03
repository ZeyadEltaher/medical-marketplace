using System.ComponentModel.DataAnnotations;
using Medical.PL.Attributes;

namespace Medical.PL.ViewModels.Account
{
    public class ForgetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        [GmailAddress(ErrorMessage = "Please enter a valid email.")]
        public string? Email { get; set; }
    }
}
