using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Data.DTOs.Recipe;
public class RecipeAddDto
{
    [Required, StringLength(100)] public required string Title { get; set; }
    public required List<string> InstructionsList { get; set; } 
    public required List<RecipeIngredient> Ingredients { get; set;}
    public List<int>? Preferences { get; set; } = [];
    [Range(1, 1440)] public int Time { get; set; }

    public bool IsPublic { get; set; } = false;
}