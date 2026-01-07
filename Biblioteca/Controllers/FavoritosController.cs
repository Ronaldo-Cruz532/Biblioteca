using Biblioteca.Models.Entities;
using Biblioteca.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Biblioteca.Controllers
{
    public class FavoritosController : Controller
    {
        private readonly BibliotecaContext _context;

        public FavoritosController(BibliotecaContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);

            var favoritos = await _context.Favoritos
                .Include(f => f.IdLibroNavigation)
                .Where(f => f.IdUsuario == userId)
                .ToListAsync();

            var model = new FavoritosViewModel
            {
                Favoritos = favoritos.Select(f => f.IdLibroNavigation).ToList()
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Toggle([FromBody] int libroId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null) return Unauthorized();

            int userId = int.Parse(userIdStr);

            var favorito = await _context.Favoritos
                .FirstOrDefaultAsync(f => f.IdUsuario == userId && f.IdLibro == libroId);

            if (favorito != null)
            {
                _context.Favoritos.Remove(favorito);
                await _context.SaveChangesAsync();
                return Ok(new { agregado = false });
            }
            else
            {
                var nuevo = new Favoritos
                {
                    IdUsuario = userId,
                    IdLibro = libroId
                };
                _context.Favoritos.Add(nuevo);
                await _context.SaveChangesAsync();
                return Ok(new { agregado = true });
            }
        }
    }
}
