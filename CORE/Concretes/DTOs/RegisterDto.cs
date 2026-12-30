using System.ComponentModel.DataAnnotations;

namespace CORE.Concretes.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "E-posta boş olamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(256, ErrorMessage = "E-posta çok uzun.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre boş olamaz.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre 8 ile 100 karakter arasında olmalı.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Compare(nameof(Password), ErrorMessage = "Şifreler aynı değil.")]
        [DataType(DataType.Password)]
        public string PasswordAgain { get; set; } = null!;
    }
}
