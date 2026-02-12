using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data.Repos;
public class RecipeAuthorsRepo (DataContext context) {
    private readonly DataContext context = context;
    public async Task<List<Recipe>?> GetAllAsync(string username) {
        var recipes = await context.Recipes
            .Include(x => x.Author)
            .Include(x => x.Preferences)
            .Include(x => x.Ingredients)
            .Include(x => x.Fans)
            .Include(x => x.Ratings)
            .Where(r => r.Author.UserName == username)
            .ToListAsync();
        if (recipes.Count == 0) return null;
        return recipes;    
    }

}
