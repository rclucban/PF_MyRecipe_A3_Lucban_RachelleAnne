using Microsoft.AspNetCore.Mvc;
using MyRecipeApp.Data;
using MyRecipeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MyRecipeApp.Controllers
{
    public class RecipesController : Controller
    {
        private readonly RecipeContext _context;
            
        public RecipesController(RecipeContext context)
        {
            _context = context;
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Recipe recipe)
        {
            if (ModelState.IsValid)
            {
                // Save to database
                _context.Recipes.Add(recipe);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(recipe);
        }
    }
}