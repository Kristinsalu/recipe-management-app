using System.ComponentModel.DataAnnotations;

namespace backend.Data.DTOs.User;
public class EmailChangeDto
{
    [Required][EmailAddress] public string? NewEmail { get; set; }
}
