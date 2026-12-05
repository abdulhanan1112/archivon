using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Archivon.Web.Models;

namespace Archivon.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var books = new List<Book>
        {
            new() { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 29.99m, CoverImageUrl = "https://images.unsplash.com/photo-1495446815901-a7297e633e8d?w=500" },
            new() { Title = "Clean Code", Author = "Robert C. Martin", Price = 24.50m, CoverImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=500" },
            new() { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Price = 35.00m, CoverImageUrl = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=500" },
            new() { Title = "Design Patterns", Author = "Erich Gamma", Price = 27.75m, CoverImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=500" }
        };

        return View(books);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Login()
    {
        return RedirectToAction("Login", "Account");
    }

    public IActionResult Signup()
    {
        return RedirectToAction("Register", "Account");
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
