using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Hendrix.Models.Scaffolded;

namespace Mission06_Hendrix.Controllers
{
    // Handles listing, adding, editing, and deleting movies in Joel's collection
    public class MoviesController : Controller
    {
        private readonly JoelHiltonContext _context;

        public MoviesController(JoelHiltonContext context)
        {
            _context = context;
        }

        // LIST: Shows all movies (Mission 7 requirement)
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // GET: Add a movie
        [HttpGet]
        public IActionResult Add()
        {
            var movie = new Movie
            {
                Year = 1888,
                Edited = 0,
                CopiedToPlex = 0
            };

            PopulateCategoryDropdown(null);
            PopulateYesNoDropdowns(movie.Edited, movie.CopiedToPlex);

            return View(movie);
        }

        // POST: Add a movie
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            ValidateRequiredFields(movie);

            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCategoryDropdown(movie.CategoryId);
            PopulateYesNoDropdowns(movie.Edited, movie.CopiedToPlex);

            return View(movie);
        }

        // GET: Edit a movie
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == id);
            if (movie == null) return NotFound();

            PopulateCategoryDropdown(movie.CategoryId);
            PopulateYesNoDropdowns(movie.Edited, movie.CopiedToPlex);

            return View(movie);
        }

        // POST: Save edited movie
        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            ValidateRequiredFields(movie);

            if (ModelState.IsValid)
            {
                _context.Movies.Update(movie);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCategoryDropdown(movie.CategoryId);
            PopulateYesNoDropdowns(movie.Edited, movie.CopiedToPlex);

            return View(movie);
        }

        // GET: Delete confirmation page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Delete the movie
        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            var movieToDelete = _context.Movies.FirstOrDefault(m => m.MovieId == movie.MovieId);
            if (movieToDelete != null)
            {
                _context.Movies.Remove(movieToDelete);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // -------------------------
        // Helper Methods
        // -------------------------

        // Validates Mission 7 required fields + year rule
        private void ValidateRequiredFields(Movie movie)
        {
            // Required: Title
            if (string.IsNullOrWhiteSpace(movie.Title))
            {
                ModelState.AddModelError(nameof(movie.Title), "Title is required.");
            }

            // Required: Year >= 1888
            if (movie.Year < 1888)
            {
                ModelState.AddModelError(nameof(movie.Year), "Year must be 1888 or later.");
            }

            // Required: Edited (must be 0 or 1)
            if (movie.Edited != 0 && movie.Edited != 1)
            {
                ModelState.AddModelError(nameof(movie.Edited), "Edited is required.");
            }

            // Required: CopiedToPlex (must be 0 or 1)
            if (movie.CopiedToPlex != 0 && movie.CopiedToPlex != 1)
            {
                ModelState.AddModelError(nameof(movie.CopiedToPlex), "CopiedToPlex is required.");
            }
        }

        // Category dropdown using Categories table
        private void PopulateCategoryDropdown(int? selectedCategoryId)
        {
            var categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", selectedCategoryId);
        }

        // Dropdowns for Edited / CopiedToPlex (0 = No, 1 = Yes)
        private void PopulateYesNoDropdowns(int editedValue, int copiedToPlexValue)
        {
            ViewBag.YesNo = new List<SelectListItem>
            {
                new SelectListItem { Text = "No", Value = "0" },
                new SelectListItem { Text = "Yes", Value = "1" }
            };

            ViewBag.SelectedEdited = editedValue.ToString();
            ViewBag.SelectedCopied = copiedToPlexValue.ToString();
        }
    }
}
