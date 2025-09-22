using EcommerceApi.Models;

public class CartItem
{
    public int Id { get; set; }

    // Foreign keys
    public string? UserId { get; set; }
    public int ProductId { get; set; }

    // Properties
    public int Quantity { get; set; }

    // Navigation properties
    public ApplicationUser? User { get; set; }
    public Product? Product { get; set; }
}
