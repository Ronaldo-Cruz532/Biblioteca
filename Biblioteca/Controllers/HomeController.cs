using Biblioteca.Models.Entities;
using Biblioteca.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Biblioteca.Controllers
{
    public class HomeController : Controller
    {
        private readonly BibliotecaContext context;

        public HomeController(BibliotecaContext context)
        {
            this.context = context;
        }

        public IActionResult Index(string genero, string buscar)
        {
            var query = context.Libros.AsQueryable();

            if (!string.IsNullOrEmpty(genero))
                query = query.Where(l => l.Genero == genero);

            if (!string.IsNullOrEmpty(buscar))
                query = query.Where(l =>
                    l.Titulo.Contains(buscar) ||
                    l.Autor.Contains(buscar));

            var libros = query.ToList();

            var generos = context.Libros
                                 .Select(l => l.Genero)
                                 .Distinct()
                                 .OrderBy(g => g)
                                 .ToList();
            ViewBag.Generos = generos;
            ViewBag.GeneroSeleccionado = genero ?? "";

            int favCount = 0;
            List<Libros> favoritos = new();
            List<int> favoritosIds = new();

            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    int userId = int.Parse(userIdClaim);

                    favoritos = context.Favoritos
                        .Include(f => f.IdLibroNavigation)
                        .Where(f => f.IdUsuario == userId)
                        .Select(f => f.IdLibroNavigation)
                        .ToList();

                    favoritosIds = favoritos.Select(f => f.Id).ToList();
                    favCount = favoritos.Count;
                }
            }

            ViewBag.FavCount = favCount;

            var vm = new LibroViewModel
            {
                Libros = libros,
                Generos = generos,
                GeneroSeleccionado = genero ?? "",
                Favoritos = favoritos,
                FavoritosIds = favoritosIds
            };

            return View(vm);
        }

        public IActionResult Detalle(int id)
        {
            var libro = context.Libros.FirstOrDefault(l => l.Id == id);
            if (libro == null) return NotFound();

            return View(libro);
        }


        public IActionResult Favoritos()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Index");

            var userId = int.Parse(User.FindFirst("UserId").Value);

            var favoritos = context.Favoritos
                                   .Include(f => f.IdLibroNavigation)
                                   .Where(f => f.IdUsuario == userId)
                                   .Select(f => f.IdLibroNavigation)
                                   .ToList();

            var generos = context.Libros
                                 .Select(l => l.Genero)
                                 .Distinct()
                                 .OrderBy(g => g)
                                 .ToList();

            ViewBag.Generos = generos;
            ViewBag.GeneroSeleccionado = "";

            ViewBag.FavCount = favoritos.Count;

            var model = new FavoritosViewModel
            {
                Favoritos = favoritos
            };

            return View(model);
        }



        [HttpPost]
        public IActionResult ToggleFavorito([FromBody] int libroId)
        {
            if (!User.Identity.IsAuthenticated)
                return Unauthorized();

            int userId = int.Parse(User.FindFirst("UserId").Value);

            var fav = context.Favoritos.FirstOrDefault(f => f.IdUsuario == userId && f.IdLibro == libroId);

            if (fav == null)
            {
                context.Favoritos.Add(new Favoritos { IdUsuario = userId, IdLibro = libroId });
            }
            else
            {
                context.Favoritos.Remove(fav);
            }
            context.SaveChanges();
            int favCount = context.Favoritos.Count(f => f.IdUsuario == userId);
            return Ok(favCount);
        }

    }
}
