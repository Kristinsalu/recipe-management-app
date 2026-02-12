using System.ComponentModel.DataAnnotations;

namespace backend.Data.DTOs.User;
public class ChangePasswordDto
{
    [Required] public string? CurrentPassword { get; set; }
    [Required] public string? NewPassword { get; set; }
}
