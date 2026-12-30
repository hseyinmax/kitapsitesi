using CORE.Abstracts.Bases;

namespace CORE.Concretes.Entities
{
    public class Author : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string? Biography { get; set; }

        public virtual ICollection<Book> Books { get; set; } = [];
    }
}
