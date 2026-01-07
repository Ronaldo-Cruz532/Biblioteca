using System;
using System.Collections.Generic;

namespace Biblioteca.Models.Entities;

public partial class Favoritos
{
    public int Id { get; set; }

    public int IdUsuario { get; set; }

    public int IdLibro { get; set; }

    public virtual Libros IdLibroNavigation { get; set; } = null!;

    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;
}
