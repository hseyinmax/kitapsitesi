using CORE.Concretes.Entities;

namespace CORE.Concretes.DTOs
{
    public class CartItemDto
    {
        public Book Book { get; set; } = null!;
        public int Quantity { get; set; }

        public decimal UnitPrice => Book.DiscountedPrice;
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}