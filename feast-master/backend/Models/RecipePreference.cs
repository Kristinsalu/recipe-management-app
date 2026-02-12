using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models;
public class RecipePreference
{
    public int Id {get; init;}
    public int RecipeId {get; init;}
    public int PreferenceId {get; init;}
    public Preference Preference {get; init;} = null!;
    [JsonIgnore] public Recipe Recipe {get; init;} = null!;
}
