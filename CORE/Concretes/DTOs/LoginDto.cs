using System.ComponentModel.DataAnnotations;

namespace CORE.Concretes.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "E-posta boş olamaz.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre boş olamaz.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}
