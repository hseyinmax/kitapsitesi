using CORE.Abstracts.Bases;

namespace CORE.Concretes.Entities
{
    public class Order : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;

        public virtual ICollection<OrderItem> Items { get; set; } = [];

        public decimal Total => Items.Sum(i => i.TotalPrice);
    }
}
