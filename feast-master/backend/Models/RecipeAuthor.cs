using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class RecipeAuthor
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public int RecipeId { get; set;}
    }
}