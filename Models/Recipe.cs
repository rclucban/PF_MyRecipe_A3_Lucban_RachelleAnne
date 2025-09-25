using System.Collections.Generic;

namespace MyRecipeApp.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<Ingredient> Ingredients { get; set; } = [];

        public Recipe()
        {
            Name = string.Empty; // Initialize the string
            Description = string.Empty;
            Ingredients = new List<Ingredient>(); // Initialize the list
        }
    }
}