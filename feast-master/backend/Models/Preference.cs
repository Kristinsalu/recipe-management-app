namespace backend.Models;
public record Preference
{
    public int Id {get; init;}
    public string? Label {get; init;}
    public string? Value {get; init;}
    public List<Recipe> Recipes { get; } = [];
}