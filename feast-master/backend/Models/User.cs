using Microsoft.AspNetCore.Identity;

namespace backend.Models
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set;}
        public string? LastName { get; set;}
        public List<PantryItem>? Pantry { get; } = [];
        public List<Recipe>? FavoriteRecipes { get; set;}
        public List<Rating>? Ratings { get; set;}
        public List<Recipe>? Recipes { get; set;}
    }
}