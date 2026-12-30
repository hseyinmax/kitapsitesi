using CORE.Abstracts.Bases;

namespace CORE.Concretes.Entities
{
    public class OrderItem : BaseEntity
    {
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;
        public int? BookId { get; set; }
        public virtual Book? Book { get; set; }

        // Kitap silinse bile siparişte adı ve satış fiyatı kalır.
        public string BookTitle { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
