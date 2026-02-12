using backend.Data.DTOs.Preference;
using backend.Models;

namespace backend.Data.DTOs.Recipe;
public class RecipeReadDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Slug { get; set; }
    public List<string>? InstructionsList { get; set; } 
    public List<RecipeIngredient>? Ingredients { get; set;}
    public List<PreferenceReadDto>? Preferences { get; set; }
    public int RatingsCount { get; set; }
    public int LikesCount { get; set; }
    public double Rating { get; set; }
    public int Time { get; set; }
    public required string AuthorUsername { get; set; }
    public required bool IsPublic { get; set; }
}
