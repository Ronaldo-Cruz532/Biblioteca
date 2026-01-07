using Biblioteca.Models.Entities;
using Biblioteca.Models.ViewModels;
using Biblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Biblioteca.Controllers
{
    public class LibrosController : Controller
    {
        private readonly LibroService libroService;
        private readonly IWebHostEnvironment env;
        private readonly BibliotecaContext context;

        public LibrosController(LibroService libroService, IWebHostEnvironment env, BibliotecaContext context)
        {
            this.libroService = libroService;
            this.env = env;
            this.context = context;
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Crear(LibroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Datos inválidos.";
                return RedirectToAction("Index", "Home");
            }

            var claim = User.FindFirstValue("UserId");
            if (claim == null)
            {
                TempData["Error"] = "Debes iniciar sesión.";
                return RedirectToAction("Login", "Account");
            }

            int usuarioId = int.Parse(claim);

            bool result = await libroService.CrearLibroAsync(model, usuarioId, env.WebRootPath);

            if (!result)
                TempData["Error"] = "No se pudo crear el libro.";
            else
                TempData["Success"] = "Libro creado correctamente.";

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Editar(EditLibroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Datos inválidos.";
                return RedirectToAction("Index", "Home");
            }

            var claim = User.FindFirstValue("UserId");
            if (claim == null)
            {
                TempData["Error"] = "Inicia sesión.";
                return RedirectToAction("Login", "Account");
            }

            int usuarioId = int.Parse(claim);
            var libro = await context.Libros.FirstOrDefaultAsync(x => x.Id == model.Id);

            if (libro == null)
            {
                TempData["Error"] = "El libro no existe.";
                return RedirectToAction("Index", "Home");
            }

            if (libro.IdUsuario != usuarioId)
            {
                TempData["Error"] = "No tienes permiso para editar este libro.";
                return RedirectToAction("Index", "Home");
            }

            bool editado = await libroService.EditarLibroAsync(model, env.WebRootPath);

            if (!editado)
                TempData["Error"] = "No se pudo editar el libro.";
            else
                TempData["Success"] = "Cambios guardados correctamente.";

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var claim = User.FindFirstValue("UserId");
            if (claim == null)
            {
                TempData["Error"] = "Inicia sesión.";
                return RedirectToAction("Login", "Account");
            }

            int usuarioId = int.Parse(claim);

            var libro = await context.Libros.FirstOrDefaultAsync(x => x.Id == id);

            if (libro == null)
            {
                TempData["Error"] = "El libro no existe.";
                return RedirectToAction("Index", "Home");
            }

            if (libro.IdUsuario != usuarioId)
            {
                TempData["Error"] = "No puedes eliminar un libro que no es tuyo.";
                return RedirectToAction("Index", "Home");
            }

            bool eliminado = await libroService.EliminarLibroAsync(libro, env.WebRootPath);

            if (!eliminado)
                TempData["Error"] = "No se pudo eliminar el libro.";
            else
                TempData["Success"] = "Libro eliminado correctamente.";

            return RedirectToAction("Index", "Home");
        }
    }
}
