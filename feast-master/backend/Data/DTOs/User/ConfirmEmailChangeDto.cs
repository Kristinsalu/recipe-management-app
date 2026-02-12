using System.ComponentModel.DataAnnotations;

namespace backend.Data.DTOs.User;
public class ConfirmEmailChangeDto
{
    [Required][EmailAddress] public string? NewEmail { get; set; }
    [Required] public string? ConfirmationToken { get; set;}
}
