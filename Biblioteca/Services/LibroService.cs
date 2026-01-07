using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Biblioteca.Models.Entities;
using Biblioteca.Models.ViewModels;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class LibroService
    {
        private readonly Repository<Libros> repoLibros;

        public LibroService(Repository<Libros> repoLibros)
        {
            this.repoLibros = repoLibros;
        }
        public IEnumerable<Libros> ObtenerTodos()
        {
            return repoLibros.GetAll();
        }
        public async Task<bool> CrearLibroAsync(LibroViewModel model, int usuarioId, string webRootPath)
        {
            try
            {
                string? rutaImagen = null;
                if (model.ImagenPortada != null)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(model.ImagenPortada.FileName);
                    var uploadDir = Path.Combine(webRootPath, "uploads", "images");
                    Directory.CreateDirectory(uploadDir);

                    var fullPath = Path.Combine(uploadDir, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await model.ImagenPortada.CopyToAsync(stream);

                    rutaImagen = fileName;
                }

                string? rutaPdf = null;
                if (model.ArchivoPdf != null)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(model.ArchivoPdf.FileName);
                    var uploadDir = Path.Combine(webRootPath, "uploads", "pdfs");
                    Directory.CreateDirectory(uploadDir);

                    var fullPath = Path.Combine(uploadDir, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await model.ArchivoPdf.CopyToAsync(stream);
                    rutaPdf = Path.Combine("uploads", "pdfs", fileName).Replace('\\', '/');
                }

                var libro = new Libros
                {
                    Titulo = model.Titulo,
                    Autor = model.Autor,
                    Genero = model.Genero,
                    Descripcion = model.Descripcion,
                    ImagenPortada = rutaImagen,
                    ArchivoPdf = rutaPdf,
                    FechaPublicacion = DateTime.Now,
                    IdUsuario = usuarioId
                };

                repoLibros.Insert(libro);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> EditarLibroAsync(EditLibroViewModel model, string webRootPath)
        {
            try
            {
                var libro = repoLibros.GetAll().FirstOrDefault(x => x.Id == model.Id);

                if (libro == null)
                    return false;

                libro.Titulo = model.Titulo;
                libro.Autor = model.Autor;
                libro.Genero = model.Genero;
                libro.Descripcion = model.Descripcion;

                if (model.NuevaPortada != null)
                {
                    if (!string.IsNullOrEmpty(libro.ImagenPortada))
                    {
                        var oldPath = Path.Combine(webRootPath, "uploads", "images", libro.ImagenPortada);
                        if (File.Exists(oldPath))
                            File.Delete(oldPath);
                    }

                    var fileName = Guid.NewGuid() + Path.GetExtension(model.NuevaPortada.FileName);
                    var uploadDir = Path.Combine(webRootPath, "uploads", "images");
                    Directory.CreateDirectory(uploadDir);

                    var fullPath = Path.Combine(uploadDir, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await model.NuevaPortada.CopyToAsync(stream);

                    libro.ImagenPortada = fileName;
                }

                if (model.NuevoPdf != null)
                {
                    if (!string.IsNullOrEmpty(libro.ArchivoPdf))
                    {
                        var oldPdfPath = Path.Combine(webRootPath, libro.ArchivoPdf.Replace('/', Path.DirectorySeparatorChar));
                        if (File.Exists(oldPdfPath))
                            File.Delete(oldPdfPath);
                    }

                    var fileName = Guid.NewGuid() + Path.GetExtension(model.NuevoPdf.FileName);
                    var uploadDir = Path.Combine(webRootPath, "uploads", "pdfs");
                    Directory.CreateDirectory(uploadDir);

                    var fullPath = Path.Combine(uploadDir, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await model.NuevoPdf.CopyToAsync(stream);

                    libro.ArchivoPdf = Path.Combine("uploads", "pdfs", fileName).Replace('\\', '/');
                }
                repoLibros.Update(libro);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> EliminarLibroAsync(Libros libro, string webRootPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(libro.ImagenPortada))
                {
                    var imgPath = Path.Combine(webRootPath, "uploads", "images", libro.ImagenPortada);
                    if (File.Exists(imgPath))
                        File.Delete(imgPath);
                }
                if (!string.IsNullOrEmpty(libro.ArchivoPdf))
                {
                    var pdfRelative = libro.ArchivoPdf.Replace('/', Path.DirectorySeparatorChar);
                    var pdfPath = Path.Combine(webRootPath, pdfRelative);
                    if (File.Exists(pdfPath))
                        File.Delete(pdfPath);
                }
                repoLibros.Delete(libro.Id);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
