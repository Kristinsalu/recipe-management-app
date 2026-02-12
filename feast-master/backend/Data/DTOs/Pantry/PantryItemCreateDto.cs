using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public record PantryItemCreateDto
    {
        public required string Title { get; init; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")] public required double Quantity { get; init; } 

        public required Unit Unit { get; init; }
    }
}