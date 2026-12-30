using System.ComponentModel.DataAnnotations;
using CORE.Utils;

namespace CORE.Concretes.DTOs
{
    public class BookCreateDto
    {
        [Required(ErrorMessage = "Kitap adı boş olamaz.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Açıklama boş olamaz.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "ISBN boş olamaz.")]
        [Isbn(ErrorMessage = "Geçerli bir ISBN girin (10 veya 13 hane).")]
        public string Isbn { get; set; } = null!;

        [RegularExpression("^(https?://|/).+", ErrorMessage = "Kapak adresi http://, https:// veya / ile başlamalı.")]
        public string? CoverImageUrl { get; set; }

        [Range(1, 10000, ErrorMessage = "Sayfa sayısı 1 ile 10000 arasında olmalı.")]
        public int PageCount { get; set; }

        [Range(1, 100000, ErrorMessage = "Fiyat 1 ile 100000 arasında olmalı.")]
        public decimal Price { get; set; }

        [Range(0, 100, ErrorMessage = "İndirim 0 ile 100 arasında olmalı.")]
        public double DiscountRate { get; set; }

        [Range(0, 100000, ErrorMessage = "Stok 0 ile 100000 arasında olmalı.")]
        public int Stock { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Yazar seçmelisiniz.")]
        public int AuthorId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Yayınevi seçmelisiniz.")]
        public int PublisherId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçmelisiniz.")]
        public int CategoryId { get; set; }
    }
}