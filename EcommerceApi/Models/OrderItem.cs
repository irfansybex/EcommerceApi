using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int Quantity { get; set; }
    [Precision(18, 2)] // 👈 EF Core 6+ only
    public decimal UnitPrice { get; set; }
}
