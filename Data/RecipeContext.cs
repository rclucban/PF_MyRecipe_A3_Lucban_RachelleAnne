using Microsoft.EntityFrameworkCore;
using MyRecipeApp.Models;

namespace MyRecipeApp.Data
{
    public class RecipeContext : DbContext
    {
        // Ang constructor na ito ay mahalaga para matanggap ang database options
        public RecipeContext(DbContextOptions<RecipeContext> options) : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
