using System.Text.Json;
using Archivon.Web.Models;

namespace Archivon.Web.Helpers;

public static class CartSession
{
    private const string CartKey = "Cart";

    public static List<CartItem> GetCart(this ISession session)
    {
        var json = session.GetString(CartKey);
        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json)!;
    }

    public static void SaveCart(this ISession session, List<CartItem> cart)
    {
        session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }

    public static void ClearCart(this ISession session)
    {
        session.Remove(CartKey);
    }
}
