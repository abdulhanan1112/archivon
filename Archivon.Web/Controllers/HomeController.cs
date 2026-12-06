using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Archivon.Web.Models;
using Archivon.Web.Repositories;

namespace Archivon.Web.Controllers;

public class HomeController : Controller
{
    private readonly IBookRepository _bookRepository;

    public HomeController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _bookRepository.GetAllBooksAsync();
        return View(books);
    }

    [HttpGet]
    public async Task<IActionResult> SearchBooks(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            var all = await _bookRepository.GetAllBooksAsync();
            return Json(all);
        }

        var books = await _bookRepository.SearchBooksAsync(searchTerm);
        return Json(books);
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
