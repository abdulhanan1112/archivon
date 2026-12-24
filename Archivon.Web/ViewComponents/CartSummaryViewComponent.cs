using Archivon.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Archivon.Web.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var count = HttpContext.Session.GetCart().Sum(i => i.Quantity);
        return View(count);
    }
}
