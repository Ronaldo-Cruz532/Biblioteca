using Biblioteca.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models.ViewModels
{
    public class LibroViewModel
    {
        [Required]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Autor { get; set; } = string.Empty;

        public string Genero { get; set; }=string.Empty;
        public string? Descripcion { get; set; }

        public IFormFile? ImagenPortada { get; set; }
        [Required]
        public IFormFile? ArchivoPdf { get; set; }
        public List<Libros> Libros { get; set; } = new List<Libros>();
        public List<string> Generos { get; set; } = new List<string>();
        public string GeneroSeleccionado { get; set; } = string.Empty;
        public List<Libros> Favoritos { get; set; } = new();
        public List<int> FavoritosIds { get; set; } = new();

    }

}
