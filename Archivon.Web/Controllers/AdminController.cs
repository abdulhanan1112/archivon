using Archivon.Web.Models;
using Archivon.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Archivon.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IBookRepository _bookRepository;

    public AdminController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Books()
    {
        var books = await _bookRepository.GetAllAsync();
        return View(books);
    }

    public IActionResult AddBook()
    {
        return View(new Book { IsAvailable = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBook(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        book.CreatedAt = DateTime.UtcNow;
        await _bookRepository.AddBookAsync(book);
        return RedirectToAction(nameof(Books));
    }

    public async Task<IActionResult> EditBook(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBook(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        await _bookRepository.UpdateBookAsync(book);
        return RedirectToAction(nameof(Books));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBook(int id)
    {
        await _bookRepository.DeleteBookAsync(id);
        return RedirectToAction(nameof(Books));
    }
}
