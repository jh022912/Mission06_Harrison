using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_GetToKnowJoel.Models;

namespace Mission06_GetToKnowJoel.Controllers;

public class HomeController : Controller
{
    private readonly MovieDbContext _context;

    public HomeController(MovieDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    [HttpGet]
    public IActionResult AddMovie()
    {
        return View();
    }
    [HttpPost]
    public IActionResult AddMovie(AddMovie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Great! Movie added!";

            ModelState.Clear();              // <-- THIS is the key line
            return View(new AddMovie());      // returns a fresh blank form
        }

        TempData["ErrorMessage"] = "Please fill out all required fields.";
        return View(movie);
    }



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