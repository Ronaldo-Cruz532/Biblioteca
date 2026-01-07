using System;
using System.Collections.Generic;

namespace Biblioteca.Models.Entities;

public partial class Usuarios
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public virtual ICollection<Favoritos> Favoritos { get; set; } = new List<Favoritos>();

    public virtual ICollection<Libros> Libros { get; set; } = new List<Libros>();
}
