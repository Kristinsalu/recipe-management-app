using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;


namespace backend.Models;

public class Recipe
{
    public int Id {get; init;}
    public required string Title { get; set; }
    public required string Slug { get; init; }
    public string? Instructions {get; set; }
    public List<RecipeIngredient> Ingredients { get; set;} = [];
    public List<Preference> Preferences { get; set;} = [];
    public int Time { get; set; }
    public List<User>? Fans { get; init; }
    public List<Rating>? Ratings { get; init; } = [];
    public User? Author {get; init;}
    public required string AuthorUsername { get; init; }
    public required bool IsPublic { get; set; } = false; 

    public List<RecipePreference> RecipePreferences { get; set;} = [];
    [NotMapped] public int LikesCount => Fans?.Count ?? 0;
    [NotMapped] public int RatingsCount => Ratings?.Count ?? 0;
    [NotMapped] public double AverageRating {
        get {
            double averageRating = 0;
            if (RatingsCount  > 0){
                double sum = Ratings?.Select(x => x.Stars).Sum() ?? 0;
                averageRating = sum / RatingsCount;
                averageRating = Math.Round(averageRating, 1);
            }
            return averageRating;
        }
    }

    [NotMapped] public List<string>? InstructionsList {
        get => string.IsNullOrEmpty(Instructions) 
            ? []
            : JsonConvert.DeserializeObject<List<string>>(Instructions);
        set => Instructions = JsonConvert.SerializeObject(value);
    }
}
