using Biblioteca.Models.Entities;
using Biblioteca.Models.ViewModels;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class UsuarioService
    {
        private readonly Repository<Usuarios> usuariosRepo;

        public UsuarioService(Repository<Usuarios>usuariosRepo)
        {
            this.usuariosRepo = usuariosRepo;
        }
        public bool CrearUsuario(UsuariosViewModel model)
        {
            var usuarioExistente = usuariosRepo.GetAll()
                .FirstOrDefault(u => u.Nombre == model.Username || u.Correo == model.Email);

            if (usuarioExistente != null) return false;

            var usuario = new Usuarios
            {
                Nombre = model.Username,
                Correo = model.Email,
                Contraseña = Sha256Helper.ComputeHash(model.Password),
                FechaRegistro = DateTime.Now
            };

            usuariosRepo.Insert(usuario);
            return true;
        }
        public Usuarios? Autenticar(string usernameOrEmail, string password)
        {
            var hash = Sha256Helper.ComputeHash(password);

            return usuariosRepo.GetAll()
                .FirstOrDefault(u =>
                    (u.Nombre == usernameOrEmail || u.Correo == usernameOrEmail) &&
                    u.Contraseña == hash);
        }
    }
}
