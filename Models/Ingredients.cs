namespace MyRecipeApp.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public string? Name { get; set; } // Add a question mark
        public string? Quantity { get; set; } // Add a question mark
        public string? UnitOfMeasure { get; set; } // Add a question mark
    }
}