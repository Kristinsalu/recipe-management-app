using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public abstract record Ingredient
    {
        public int Id { get; init; }
        public required string Title { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")] public double Quantity { get; set; } 

        public Unit Unit { get; set; }
    }


    
    public enum Unit{
        tk,
        tl,
        sl,
        ml,
        dl,
        l ,
        g ,
        kg,
    }
}
