using System;
using System.Collections.Generic;

namespace Biblioteca.Models.Entities;

public partial class Libros
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Autor { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? ImagenPortada { get; set; }

    public string? ArchivoPdf { get; set; }

    public DateTime FechaPublicacion { get; set; }

    public int IdUsuario { get; set; }

    public string Genero { get; set; } = null!;

    public virtual ICollection<Favoritos> Favoritos { get; set; } = new List<Favoritos>();

    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;
}
