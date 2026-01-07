using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models.ViewModels
{
    public class UsuariosViewModel
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
