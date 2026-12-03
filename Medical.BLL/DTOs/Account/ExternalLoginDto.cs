using Microsoft.AspNetCore.Authentication;

namespace Medical.BLL.DTOs.Account;

public sealed class ExternalLoginDto
{
    public AuthenticationProperties Properties { get; set; } = new();
}
