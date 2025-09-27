using System.ComponentModel.DataAnnotations;

namespace Ujet.Application.Common.DTOs.Auth;
public class ResetPasswordRequestDto
{
    [Required, EmailAddress]
    public required string Email { get; set; }
}
