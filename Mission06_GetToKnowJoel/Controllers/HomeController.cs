using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission06_GetToKnowJoel.Models;

namespace Mission06_GetToKnowJoel.Controllers;

// The controller handles incoming HTTP requests, interacts with the database,
// and returns the appropriate view (HTML page) to the user.
public class HomeController : Controller
{
    // _context is our database connection — injected via dependency injection in Program.cs
    private readonly MovieDbContext _context;

    public HomeController(MovieDbContext context)
    {
        _context = context;
    }

    // ==================== PAGE ACTIONS ====================

    // GET: Home page
    public IActionResult Index()
    {
        return View();
    }

    // GET: About Joel page
    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    // ==================== MOVIE LIST (READ) ====================

    // GET: Displays all movies in a table
    public IActionResult MovieList()
    {
        // .Include(m => m.Category) performs a JOIN so we can display CategoryName instead of just CategoryId
        // .OrderBy(m => m.Title) sorts alphabetically by title
        // .ToList() executes the query and returns the results as a List<Movie>
        var movies = _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToList();

        return View(movies);
    }

    // ==================== ADD MOVIE (CREATE) ====================

    // GET: Shows the blank Add Movie form
    [HttpGet]
    public IActionResult AddMovie()
    {
        // ViewBag passes the list of categories to the view for the dropdown menu
        ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
        return View();
    }

    // POST: Processes the submitted Add Movie form
    [HttpPost]
    public IActionResult AddMovie(Movie movie)
    {
        // ModelState.IsValid checks all [Required], [Range], etc. validation attributes on the Movie model
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);     // Stages the new movie to be inserted
            _context.SaveChanges();          // Executes the INSERT SQL command

            TempData["SuccessMessage"] = "Great! Movie added!";

            ModelState.Clear();              // Clears form validation state so the new blank form doesn't show errors
            return View(new Movie());        // Returns a fresh blank form
        }

        // If validation failed, re-display the form with error messages and the user's input preserved
        TempData["ErrorMessage"] = "Please fill out all required fields.";
        ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
        return View(movie);
    }

    // ==================== EDIT MOVIE (UPDATE) ====================

    // GET: Loads the Edit form pre-populated with the movie's current data
    [HttpGet]
    public IActionResult EditMovie(int id)
    {
        // .Find(id) searches by primary key — fast and simple
        var movie = _context.Movies.Find(id);
        if (movie == null)
        {
            return NotFound();  // Returns a 404 page if the movie ID doesn't exist
        }

        ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
        return View(movie);
    }

    // POST: Saves the edited movie data back to the database
    [HttpPost]
    public IActionResult EditMovie(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Update(movie);  // Tells EF Core this existing record has changes
            _context.SaveChanges();          // Executes the UPDATE SQL command

            TempData["SuccessMessage"] = "Movie updated successfully!";
            return RedirectToAction("MovieList");  // Sends the user back to the movie list
        }

        ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
        return View(movie);
    }

    // ==================== DELETE MOVIE ====================

    // POST: Deletes a movie from the database
    // Uses [HttpPost] instead of GET so that a movie can't be accidentally deleted by visiting a URL
    [HttpPost]
    public IActionResult DeleteMovie(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);  // Stages the movie for deletion
            _context.SaveChanges();          // Executes the DELETE SQL command
            TempData["SuccessMessage"] = $"\"{movie.Title}\" has been deleted.";
        }

        return RedirectToAction("MovieList");
    }

    // ==================== OTHER PAGES ====================

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}