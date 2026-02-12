using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public record PantryItem : Ingredient
    {
        [Required]
        public string? UserId {get; init;}   
    }
}