using CORE.Abstracts.Bases;
using System.ComponentModel.DataAnnotations;

namespace CORE.Concretes.Entities
{
    public class Book : BaseEntity
    {

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public string? CoverImageUrl { get; set; }

        public int PageCount { get; set; }
        public decimal Price { get; set; }
        public double DiscountRate { get; set; }

        [ConcurrencyCheck]
        public int Stock { get; set; }

        public decimal DiscountedPrice => Math.Round(Price * (100 - (decimal)DiscountRate) / 100, 2, MidpointRounding.AwayFromZero);

        public int AuthorId { get; set; }
        public virtual Author Author { get; set; } = null!;
        public int PublisherId { get; set; }
        public virtual Publisher Publisher { get; set; } = null!;
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;
    }
}