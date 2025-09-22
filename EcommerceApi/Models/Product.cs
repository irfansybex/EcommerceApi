using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        [Precision(18, 2)] // 👈 EF Core 6+ only
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}
