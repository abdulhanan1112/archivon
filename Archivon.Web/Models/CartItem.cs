namespace Archivon.Web.Models;

public class CartItem
{
    public const int MaxQuantity = 20;

    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public decimal Subtotal => Price * Quantity;
}
