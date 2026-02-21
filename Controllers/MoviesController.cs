using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission07_Madruga.Data;
using Mission07_Madruga.Models;
using Mission07_Madruga.Models.ViewModels;

namespace Mission07_Madruga.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieCollectionContext _context;

        public MoviesController(MovieCollectionContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // EDIT (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == id);
            if (movie == null) return NotFound();

            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                movie.CategoryId);

            var vm = new MovieEditViewModel
            {
                MovieId = movie.MovieId,
                CategoryId = movie.CategoryId,
                Title = movie.Title,
                Year = movie.Year,
                Director = movie.Director,
                Rating = movie.Rating,
                Edited = movie.Edited,
                LentTo = movie.LentTo,
                CopiedToPlex = movie.CopiedToPlex,
                Notes = movie.Notes
            };

            return View(vm);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MovieEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    _context.Categories.OrderBy(c => c.CategoryName).ToList(),
                    "CategoryId",
                    "CategoryName",
                    vm.CategoryId);

                return View(vm);
            }

            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == vm.MovieId);
            if (movie == null) return NotFound();

            movie.CategoryId = vm.CategoryId;
            movie.Title = vm.Title.Trim();
            movie.Year = vm.Year!.Value;
            movie.Director = vm.Director;
            movie.Rating = vm.Rating;
            movie.Edited = vm.Edited!.Value;
            movie.LentTo = vm.LentTo;
            movie.CopiedToPlex = vm.CopiedToPlex!.Value;
            movie.Notes = vm.Notes;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // DELETE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int movieId)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == movieId);
            if (movie == null) return NotFound();

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
