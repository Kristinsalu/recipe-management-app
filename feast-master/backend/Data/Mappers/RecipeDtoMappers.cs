using backend.Data.DTOs.Recipe;
using backend.Models;

namespace backend.Data.Mappers;
public static class RecipeDtoMappers
{
    public static RecipeReadDto ToRecipeReadDto(this Recipe m){
        return new RecipeReadDto{
            Id = m.Id,
            Title = m.Title,
            Slug = m.Slug,
            InstructionsList = m.InstructionsList,
            Ingredients = m.Ingredients,
            Rating = m.AverageRating,
            RatingsCount = m.RatingsCount,
            Time = m.Time,
            Preferences = m.Preferences.Select(x => x.ToPreferenceReadDto()).ToList(),
            LikesCount = m.LikesCount,
            AuthorUsername = m.AuthorUsername,
            IsPublic = m.IsPublic
        };
    }

    public static Recipe ToNewRecipe(this RecipeAddDto m, string author, List<Preference>? preferences){
        return new Recipe{
            Title = m.Title,
            Slug = m.Title.ToLower().Replace(" ", "-"),
            InstructionsList = m.InstructionsList,
            Ingredients = m.Ingredients,
            Time = m.Time,
            Preferences = preferences ?? [],
            AuthorUsername = author,
            IsPublic = m.IsPublic
        };
    }

    public static Recipe ToEditedRecipe(this RecipeAddDto dto, Recipe old){
        old.Title = dto.Title;
        old.InstructionsList = dto.InstructionsList;
        old.Time = dto.Time;
        old.IsPublic = dto.IsPublic;
        return old;
    }

    public static RecipeAddDto ToRecipeAddDto(this Recipe recipe){
        return new RecipeAddDto{
            Title = recipe.Title,
            InstructionsList = recipe.InstructionsList ?? [],   
            Ingredients = recipe.Ingredients,
            Preferences = recipe.Preferences.Select(x=> x.Id).ToList(),
            Time = recipe.Time,
            IsPublic = recipe.IsPublic
        };
    }

}
