using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Archivon.Web.Models;
using Archivon.Web.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace Archivon.Web.Controllers;

public class HomeController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemoryCache _cache;

    public HomeController(IBookRepository bookRepository, IMemoryCache cache)
    {
        _bookRepository = bookRepository;
        _cache = cache;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        if (!_cache.TryGetValue("Books_All", out IEnumerable<Book>? books))
        {
            books = await _bookRepository.GetAllBooksAsync();
            _cache.Set("Books_All", books, TimeSpan.FromMinutes(5));
        }
        return View((List<Book>)books);
    }

    [AllowAnonymous]
    public IActionResult Login()
    {
        return RedirectToAction("Login", "Account");
    }

    [AllowAnonymous]
    public IActionResult Signup()
    {
        return RedirectToAction("Register", "Account");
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

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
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
