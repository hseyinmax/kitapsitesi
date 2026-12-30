using System.ComponentModel.DataAnnotations;

namespace CORE.Concretes.DTOs
{
    public class OrderCreateDto
    {
        [Required(ErrorMessage = "Ad soyad boş olamaz.")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Telefon boş olamaz.")]
        [RegularExpression(@"^[0-9 +()\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası girin.")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Adres boş olamaz.")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
        public string Address { get; set; } = null!;

        public decimal Total { get; set; }
    }
}
