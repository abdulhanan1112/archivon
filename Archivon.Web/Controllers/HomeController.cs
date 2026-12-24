using Archivon.Web.Models;
using Archivon.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Archivon.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemoryCache _cache;

    public HomeController(IBookRepository bookRepository, IMemoryCache cache)
    {
        _bookRepository = bookRepository;
        _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
        return View(await GetCachedBooksAsync());
    }

    [HttpGet]
    public async Task<IActionResult> SearchBooks(string? searchTerm)
    {
        var books = string.IsNullOrWhiteSpace(searchTerm)
            ? await GetCachedBooksAsync()
            : await _bookRepository.SearchBooksAsync(searchTerm.Trim());

        return PartialView("_BookList", books);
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

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? id)
    {
        return View(new ErrorViewModel { StatusCode = id ?? 500 });
    }

    private async Task<List<Book>> GetCachedBooksAsync()
    {
        if (!_cache.TryGetValue("books", out List<Book>? books) || books == null)
        {
            books = await _bookRepository.GetAllAsync();
            _cache.Set("books", books, TimeSpan.FromMinutes(5));
        }

        return books;
    }
}
