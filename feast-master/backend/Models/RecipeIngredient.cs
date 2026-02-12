using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public record RecipeIngredient : Ingredient
    {
        public int RecipeId {get; set;}
    }
}