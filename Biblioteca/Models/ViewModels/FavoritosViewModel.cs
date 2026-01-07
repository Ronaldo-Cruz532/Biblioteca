using Biblioteca.Models.Entities;
using System.Collections.Generic;

namespace Biblioteca.Models.ViewModels
{
    public class FavoritosViewModel
    {
        public List<Libros> Favoritos { get; set; } = new();
    }
}
