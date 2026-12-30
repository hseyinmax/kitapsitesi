using CORE.Abstracts.Bases;

namespace CORE.Concretes.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;

        public virtual ICollection<Book> Books { get; set; } = [];
    }
}
