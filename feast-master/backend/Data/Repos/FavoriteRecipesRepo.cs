using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data.Repos;
public class FavoriteRecipesRepo(DataContext context){
    private readonly DataContext context = context;

    public async Task<FavoriteRecipe?> GetAsync(string userId, int recipeId) =>
        await context.FavoriteRecipes
            .Where(x => x.UserId == userId && x.RecipeId == recipeId)
            .FirstOrDefaultAsync();

    public async Task<FavoriteRecipe> CreateAsync(string userId, int recipeId) {
        var fr = new FavoriteRecipe{
            UserId = userId,
            RecipeId = recipeId
        };
        await context.FavoriteRecipes.AddAsync(fr);
        await context.SaveChangesAsync();
        return fr;
    }

    public async Task<FavoriteRecipe?> DeleteAsync(int id){
        var fr = await context.FavoriteRecipes.FirstOrDefaultAsync(x => x.Id == id);
        if(fr is null) return null;
        context.FavoriteRecipes.Remove(fr);
        await context.SaveChangesAsync();
        return fr;
    }

    public async Task<List<Recipe>?> GetAllAsync(string userId)
    {
        var favoriteIds = await context.FavoriteRecipes.Where(x => x.UserId == userId).Select(x => x.RecipeId).ToListAsync();
        return await context.Recipes
            .Include(x => x.Preferences)
            .Include(x => x.Ingredients)
            .Include(x => x.Fans)
            .Include(x => x.Ratings)
            .Where(r => favoriteIds.Contains(r.Id))
            .ToListAsync();
    }
}