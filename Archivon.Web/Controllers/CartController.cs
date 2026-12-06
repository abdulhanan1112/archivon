using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Archivon.Web.Models;
using Archivon.Web.Repositories;

namespace Archivon.Web.Controllers;

public class CartController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IRepository<Book> _repo;

    public CartController(IBookRepository bookRepository, IRepository<Book> repo)
    {
        _bookRepository = bookRepository;
        _repo = repo;
    }

    private List<CartItem> GetCart()
    {
        var json = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(json) ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int bookId)
    {
        var book = await _repo.GetByIdAsync(bookId);
        if (book == null) return NotFound();

        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.BookId == bookId);
        if (existing == null)
            cart.Add(new CartItem { BookId = book.Id, Title = book.Title, Price = book.Price, Quantity = 1 });
        else
            existing.Quantity++;

        SaveCart(cart);
        return Json(new { success = true, title = book.Title });
    }

    [HttpPost]
    public IActionResult Remove(int bookId)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.BookId == bookId);
        SaveCart(cart);
        return RedirectToAction("Index");
    }
}
