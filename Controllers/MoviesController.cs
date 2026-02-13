using Microsoft.AspNetCore.Mvc;
using Mission06_Hendrix.Data;
using Mission06_Hendrix.Models;

namespace Mission06_Hendrix.Controllers
{
    // Controller that handles movie-related pages (adding and viewing movies)
    public class MoviesController : Controller
    {
        // Database context used to access the Movies table
        private readonly MovieContext _context;

        // Constructor that receives the database context through dependency injection
        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // Displays the Add Movie form
        [HttpGet]
        public IActionResult Add()
        {
            return View(new Movie());
        }

        // Handles form submission and saves the movie to the database
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            // Only save the movie if validation passes
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);   // Add movie to database
                _context.SaveChanges();       // Commit changes

                return View("Confirmation", movie);
            }

            // If validation fails, reload the form
            return View(movie);
        }

        // Displays all movies stored in the database
        public IActionResult List()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }
    }
}

