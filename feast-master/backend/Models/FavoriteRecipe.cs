namespace backend.Models
{
    public class FavoriteRecipe
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public int RecipeId { get; set;}
    }
}