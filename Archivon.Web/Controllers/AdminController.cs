using Archivon.Web.Hubs;
using Archivon.Web.Models;
using Archivon.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;

namespace Archivon.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemoryCache _cache;
    private readonly IHubContext<NotificationHub> _hubContext;

    public AdminController(IBookRepository bookRepository, IMemoryCache cache, IHubContext<NotificationHub> hubContext)
    {
        _bookRepository = bookRepository;
        _cache = cache;
        _hubContext = hubContext;
    }

    public async Task<IActionResult> Dashboard()
    {
        var books = (await _bookRepository.GetAllBooksAsync()).ToList();
        ViewBag.Total = books.Count;
        ViewBag.Available = books.Count(b => b.IsAvailable);
        ViewBag.Unavailable = books.Count(b => !b.IsAvailable);
        return View();
    }

    public async Task<IActionResult> Books()
    {
        var books = await _bookRepository.GetAllBooksAsync();
        return View(books);
    }

    [HttpGet]
    public IActionResult Create() => View(new Book { IsAvailable = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid) return View(book);
        await _bookRepository.AddBookAsync(book);
        _cache.Remove("Books_All");
        await _hubContext.Clients.Group("admins").SendAsync("ReceiveAdminNotification", new { message = $"A new book has been added: {book.Title}." });
        return RedirectToAction(nameof(Books));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Book book)
    {
        if (!ModelState.IsValid) return View(book);
        await _bookRepository.UpdateBookAsync(book);
        _cache.Remove("Books_All");
        await _hubContext.Clients.Group("admins").SendAsync("ReceiveAdminNotification", new { message = $"Book updated: {book.Title}." });
        return RedirectToAction(nameof(Books));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        await _bookRepository.DeleteBookAsync(id);
        _cache.Remove("Books_All");
        if (book != null)
            await _hubContext.Clients.Group("admins").SendAsync("ReceiveAdminNotification", new { message = $"Book deleted: {book.Title}." });
        return RedirectToAction(nameof(Books));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id, bool isAvailable)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        await _bookRepository.SetAvailabilityAsync(id, isAvailable);
        _cache.Remove("Books_All");
        if (book != null)
            await _hubContext.Clients.Group("admins").SendAsync("ReceiveAdminNotification", new { message = $"Book availability changed: {book.Title}." });
        return RedirectToAction(nameof(Books));
    }
}
