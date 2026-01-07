using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models.ViewModels
{
    public class EditLibroViewModel
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = null!;
        public string Autor { get; set; } = null!;
        public string? Descripcion { get; set; }
        public string Genero { get; set; } = null!;

        public IFormFile? NuevaPortada { get; set; }
        [Required]
        public IFormFile? NuevoPdf { get; set; }
    }
}
