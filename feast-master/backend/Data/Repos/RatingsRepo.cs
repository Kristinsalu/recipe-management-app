using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data.Repos;
public class RatingsRepo(DataContext context)
{
    private readonly DataContext context = context;

    public async Task<Rating?> GetAsync(string userId, int recipeId) =>
        await context.Ratings.FirstOrDefaultAsync(r => r.UserId == userId && r.RecipeId == recipeId);
    
    public async Task<Rating> CreateAsync(int recipeId, int stars, string userId) {

        var rating = new Rating{
        UserId = userId,
        Stars = stars,
        RecipeId = recipeId
    };
        await context.Ratings.AddAsync(rating);
        await context.SaveChangesAsync();
        return rating;
    }

    public async Task<Rating?> UpdateRating(string userId, int recipeId, int stars){
        
        var rating = await GetAsync(userId, recipeId);
        if(rating is null) return null;

        rating.Stars = stars;
        context.Update(rating);
        
        await context.SaveChangesAsync();
        return rating;
    }

    public async Task<Rating?> DeleteAsync(int id){
        var rating = await context.Ratings.FirstOrDefaultAsync(x => x.Id == id);
        if(rating is null) return null;
        context.Ratings.Remove(rating);
        await context.SaveChangesAsync();
        return rating;
    }

    public async Task<List<Recipe>?> GetAllAsync(string userId)
    {
        var ratingIds = await context.Ratings.Where(x => x.UserId == userId).Select(x => x.RecipeId).ToListAsync();
        return await context.Recipes.Where(r => ratingIds.Contains(r.Id)).ToListAsync();
    }
    public async Task<List<int>> GetRecipeRatingsList(int recipeId){
        var ratings =  await context.Ratings.Where(x => x.RecipeId == recipeId).Select(x => x.Stars).ToListAsync();
        return ratings;
    }
        
}