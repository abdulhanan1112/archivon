using System.Security.Claims;
using Archivon.Web.Helpers;
using Archivon.Web.Hubs;
using Archivon.Web.Models;
using Archivon.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Archivon.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IHubContext<NotificationHub> _hubContext;

    public CartController(IBookRepository bookRepository, IHubContext<NotificationHub> hubContext)
    {
        _bookRepository = bookRepository;
        _hubContext = hubContext;
    }

    public IActionResult Index()
    {
        return View(HttpContext.Session.GetCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null || !book.IsAvailable)
        {
            return NotFound(new { success = false, message = "This book is not available." });
        }

        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(c => c.BookId == bookId);

        if (item == null)
        {
            item = new CartItem { BookId = book.Id };
            cart.Add(item);
        }

        if (item.Quantity >= CartItem.MaxQuantity)
        {
            return BadRequest(new { success = false, message = $"You can order up to {CartItem.MaxQuantity} copies of a book." });
        }

        item.Title = book.Title;
        item.Author = book.Author;
        item.CoverImageUrl = book.CoverImageUrl;
        item.Price = book.Price;
        item.Quantity++;

        return await SaveAndRespond(cart, $"{book.Title} added to your cart.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int bookId)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null)
        {
            return NotFound(new { success = false, message = "This book is no longer in your cart." });
        }

        cart.Remove(item);
        return await SaveAndRespond(cart, $"{item.Title} removed from your cart.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int bookId, int quantity)
    {
        if (quantity < 1 || quantity > CartItem.MaxQuantity)
        {
            return BadRequest(new { success = false, message = $"Quantity must be between 1 and {CartItem.MaxQuantity}." });
        }

        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null)
        {
            return NotFound(new { success = false, message = "This book is no longer in your cart." });
        }

        item.Quantity = quantity;
        return await SaveAndRespond(cart, "Quantity updated.", item.Subtotal);
    }

    private async Task<IActionResult> SaveAndRespond(List<CartItem> cart, string message, decimal itemSubtotal = 0)
    {
        HttpContext.Session.SaveCart(cart);
        var cartCount = cart.Sum(i => i.Quantity);

        // Keeps the user's other open tabs in sync.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _hubContext.Clients.Group($"user_{userId}")
            .SendAsync("ReceiveNotification", new { message, cartCount });

        return Json(new
        {
            success = true,
            message,
            cartCount,
            itemSubtotal = itemSubtotal.ToString("N2"),
            cartTotal = cart.Sum(i => i.Subtotal).ToString("N2")
        });
    }
}
