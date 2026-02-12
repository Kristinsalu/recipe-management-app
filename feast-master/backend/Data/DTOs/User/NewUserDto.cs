using System.ComponentModel.DataAnnotations;
using backend.Data.DTOs.Recipe;

namespace backend.Data.DTOs.User
{
    public class NewUserDto
    {
        [Required] public string? UserName { get; set; }
        [Required] public string? FirstName { get; set; }
        [Required] public string? LastName { get; set; }
        [Required] public string? Email { get; set; }
        [Required] public string? Token { get; set; }
        [Required] public List<RecipeReadDto>? FavoriteRecipes { get; set; }
    }
}