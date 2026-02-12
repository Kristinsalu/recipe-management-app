using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Data.DTOs.Rating
{
    public class CreateRatingDTO
    {
        public int RecipeId { get; set; }
        [Range(1, 5, ErrorMessage = "Value for {0} must be between {1} and {2}.")] public int Stars { get; set; }

    }
}