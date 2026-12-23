using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Text.Json;
using Archivon.Web.Hubs;
using Archivon.Web.Models;
using Archivon.Web.Repositories;

namespace Archivon.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IRepository<Book> _repo;
    private readonly IAntiforgery _antiforgery;
    private readonly IHubContext<NotificationHub> _hubContext;

    public CartController(IBookRepository bookRepository, IRepository<Book> repo, IAntiforgery antiforgery, IHubContext<NotificationHub> hubContext)
    {
        _bookRepository = bookRepository;
        _repo = repo;
        _antiforgery = antiforgery;
        _hubContext = hubContext;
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

    private int GetCartCount(List<CartItem> cart)
    {
        return cart.Sum(i => i.Quantity);
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId)
    {
        var book = await _repo.GetByIdAsync(bookId);
        if (book == null) return NotFound(new { success = false, message = "Book not found." });

        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.BookId == bookId);
        if (existing == null)
            cart.Add(new CartItem { BookId = book.Id, Title = book.Title, Price = book.Price, Quantity = 1 });
        else
            existing.Quantity++;

        SaveCart(cart);
        var count = GetCartCount(cart);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId != null)
        {
            await _hubContext.Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", new
            {
                title = book.Title,
                message = $"{book.Title} added to your cart successfully!",
                cartCount = count
            });
        }

        return Json(new { success = true, title = book.Title, cartCount = count, message = "Book added to cart successfully." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int bookId)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null) return NotFound(new { success = false, message = "Item not found in cart." });

        cart.RemoveAll(c => c.BookId == bookId);
        SaveCart(cart);
        var count = GetCartCount(cart);
        
        return Json(new { success = true, cartCount = count, message = "Book removed from cart." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int bookId, int quantity)
    {
        if (quantity < 1) return BadRequest(new { success = false, message = "Quantity must be at least 1." });

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null) return NotFound(new { success = false, message = "Item not found in cart." });

        item.Quantity = quantity;
        SaveCart(cart);
        var count = GetCartCount(cart);
        
        return Json(new { success = true, cartCount = count, message = "Quantity updated." });
    }
}
