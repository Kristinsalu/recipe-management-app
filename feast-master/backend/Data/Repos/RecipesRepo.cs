using backend.Data.DTOs.Recipe;
using backend.Data.Mappers;
using backend.Helper;
using backend.Models;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace backend.Data.Repos;
public class RecipesRepo(DataContext context)
{
    private readonly DataContext context = context;
    public async Task<List<Recipe>> Get(QueryObject query, User? authorizedUser ) {
        var recipes = context.Recipes
            .AsExpandable()
            .Include(x => x.Preferences)
            .Include(x => x.Ingredients)
            .Include(x => x.Fans)
            .Include(x => x.Ratings)
            .AsQueryable();

        // Filter: isPublic or user is author
        recipes = recipes.Where(x => x.IsPublic == true || x.Author == authorizedUser );

        // Filter: preferences
        if (!string.IsNullOrWhiteSpace(query.Preferences)){
            var preferencesIds = query.Preferences
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.TryParse(x.Trim(), out var id) ? id : (int?)null) 
                .Where(id => id.HasValue) 
                .Select(id => id.Value) 
                .ToList();

            if (preferencesIds?.Count > 0){
                foreach (var preferenceId in preferencesIds){
                    recipes = recipes.Where(x => x.Preferences.Any(p => p.Id == preferenceId));
                }
            }
        }

        // Filter: pantry & query ingredients
        List<string> queryedIngredients = await GetAllQueryableIngredients(query, authorizedUser) ?? [];
        if (queryedIngredients.Count > 0) {
            var predicate = PredicateBuilder.New<Recipe>();
            foreach (string keyword in queryedIngredients){
                predicate = predicate.Or(p => p.Title.ToLower().Contains(keyword.ToLower()));
                predicate = predicate.Or(p => p.Ingredients.Any(x => x.Title.ToLower().Contains(keyword.ToLower())));
            } 
            
            recipes = recipes.Where(predicate);
        }

        // Sortings
        if (!string.IsNullOrWhiteSpace(query.SortBy)) recipes = Sort(recipes, query.SortBy, query.IsAsc, queryedIngredients);
        recipes = recipes.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize);   // paginating;
        return await recipes.ToListAsync();
    }

    private async Task<List<string>?> GetAllQueryableIngredients(QueryObject query, User? authorizedUser){
        List<string> all = [];

        // Pantry ingredients
        if (query.UsePantry == true && authorizedUser != null){
            var user = await context.Users.Include(x => x.Pantry).FirstOrDefaultAsync(x => x.Id == authorizedUser.Id);
            if (user != null && user.Pantry != null) {
                foreach (PantryItem item in user.Pantry) {
                    if (item.Title != null) all.Add(item.Title.ToLower()); 
                }
            }
        }

        // Queried ingredients
        if (!string.IsNullOrWhiteSpace(query.Ingredients)){
            var queryList = query.Ingredients
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(ingredient => ingredient.Trim().ToLower()) 
                .ToList();                                         

            foreach (string ingredient in queryList) {
                all.Add(ingredient);
            }
        }
        return all;
    } 

    private static IQueryable<Recipe> Sort(IQueryable<Recipe> sql, string sortBy, bool isAsc, List<string>? ingredients){
        if (sortBy.Equals("title", StringComparison.OrdinalIgnoreCase)){
            sql = isAsc ? sql.OrderBy(r => r.Title) : sql.OrderByDescending(r => r.Title);
        }
        if (sortBy.Equals("rating", StringComparison.OrdinalIgnoreCase)){
            var tmpSql = sql
                .Select(r => new
                {
                    Recipe = r,
                    AverageRating = r.Ratings.Any() ? r.Ratings.Average(rt => rt.Stars) : 0
                });
            
            tmpSql = isAsc ?  tmpSql.OrderBy(r => r.AverageRating) : tmpSql.OrderByDescending(r => r.AverageRating);

            sql = tmpSql.Select(r => r.Recipe).AsQueryable();
        }
        if (sortBy.Equals("matches", StringComparison.OrdinalIgnoreCase) && ingredients?.Count != 0) {
            var tmpSql = sql
                .Select(recipe => new
                {
                    Recipe = recipe,
                    MatchCount = recipe.Ingredients.Any() ? recipe.Ingredients.Count(i => ingredients.Contains(i.Title)
                    ) : 0
                });

                tmpSql = isAsc ?  tmpSql.OrderBy(r => r.MatchCount) : tmpSql.OrderByDescending(r => r.MatchCount);
                sql = tmpSql.Select(r => r.Recipe).AsQueryable();
        }
        if (sortBy.Equals("time", StringComparison.OrdinalIgnoreCase)){
            sql = isAsc ? sql.OrderBy(r => r.Time) : sql.OrderByDescending(r => r.Time);
        }
        if (sortBy.Equals("ingrNr", StringComparison.OrdinalIgnoreCase)){
            sql = isAsc ? sql.OrderBy(r => r.Ingredients!.Count()) : sql.OrderByDescending(r => r.Ingredients!.Count());
        }
        return sql;
    }

    public async Task<Recipe?> GetByIdAsync(int id){
        return await context.Recipes
            .Include(x => x.Preferences)
            .Include(x => x.Ingredients)
            .Include(x => x.Fans)
            .Include(x => x.Ratings)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Recipe?> Create(RecipeAddDto dto, string username){
        var preferenceIds = dto.Preferences?.ToList() ?? [];
        dto.Ingredients?.RemoveAll(ingredient => string.IsNullOrWhiteSpace(ingredient.Title));
        var validPreferences = await context.Preferences.Where(p => preferenceIds.Contains(p.Id)).ToListAsync();
        var newRecipe = dto.ToNewRecipe(username, validPreferences);
        try {
            context.Recipes.Add(newRecipe);
            await context.SaveChangesAsync();
        }
        catch(Exception ex){
            Console.WriteLine($"Error creating recipe: {ex.Message}");
            return null;
        }
        
        return newRecipe;
    }
    public async Task<bool> UpdateAsync(int id, RecipeAddDto dto)
    {
        var existingRecipe = await context.Recipes
            .Include(r => r.RecipePreferences)
            .ThenInclude(rp => rp.Preference)
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (existingRecipe == null) return false;
        
        List<int> newPreferenceIds = [];
        if (dto.Preferences?.Count != 0){
            newPreferenceIds = await context.Preferences
                .Where(p => dto.Preferences.Contains(p.Id))
                .Select(x => x.Id)
                .ToListAsync();
            if (newPreferenceIds == null || newPreferenceIds.Count == 0) return false;
        }
        
        try {
            // Remove unselected preferences
            var preferencesToRemove = existingRecipe.RecipePreferences
                .Where(rp => !newPreferenceIds.Contains(rp.PreferenceId))
                .ToList();
            foreach (var preferenceToRemove in preferencesToRemove) context.RecipePreferences.Remove(preferenceToRemove);

            // Add newly selected preferences
            var existingPreferenceIds = existingRecipe.RecipePreferences.Select(rp => rp.PreferenceId).ToList();
            var preferencesToAdd = newPreferenceIds
                .Where(id => !existingPreferenceIds.Contains(id))
                .Select(id => new RecipePreference
                {
                    RecipeId = existingRecipe.Id,
                    PreferenceId = id
                })
                .ToList();
            foreach (var preferenceToAdd in preferencesToAdd) context.RecipePreferences.Add(preferenceToAdd);

            // Remove unwanted ingredients (those not in dto.Ingredients based on Title)
            var ingredientsToRemove = existingRecipe.Ingredients
                .Where(e => !dto.Ingredients.Any(i => i.Title == e.Title))
                .ToList();
            foreach (var ingredientToRemove in ingredientsToRemove)
                context.RecipeIngredients.Remove(ingredientToRemove);

            // Add or update ingredients based on Title
            foreach (var ingredientDto in dto.Ingredients){
                var existingIngredient = existingRecipe.Ingredients.FirstOrDefault(i => i.Title == ingredientDto.Title);

                if (existingIngredient != null){
                    existingIngredient.Quantity = ingredientDto.Quantity;
                    existingIngredient.Unit = ingredientDto.Unit;
                    context.Entry(existingIngredient).State = EntityState.Modified;
                }
                else{
                    var newIngredient = new RecipeIngredient{
                        RecipeId = existingRecipe.Id,
                        Title = ingredientDto.Title,
                        Quantity = ingredientDto.Quantity,
                        Unit = ingredientDto.Unit
                    };
                    context.RecipeIngredients.Add(newIngredient);
                }
            }

            var updatedRecipe = dto.ToEditedRecipe(existingRecipe);
            context.Recipes.Update(updatedRecipe);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex){
            Console.WriteLine($"Error updating recipe: {ex.Message}");
            return false;
        }
    }

    public async Task<Recipe?> DeleteAsync(int id){
        var recipe = await context.Recipes.FirstOrDefaultAsync(x => x.Id == id);
        if(recipe is null) return null;
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync();
        return recipe;
    }

    public async Task<bool> RecipeExists(int id) => await context.Recipes.AnyAsync(x => x.Id == id);
    public async Task<bool> RecipeExistsString(string title) => await context.Recipes.AnyAsync(x => x.Title == title);
}
