using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Archivon.Web.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        var items = string.IsNullOrEmpty(cartJson)
            ? new List<Archivon.Web.Models.CartItem>()
            : JsonSerializer.Deserialize<List<Archivon.Web.Models.CartItem>>(cartJson)!;
        var count = items.Sum(i => i.Quantity);
        return View(count);
    }
}
