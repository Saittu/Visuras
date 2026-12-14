using Microsoft.EntityFrameworkCore;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Domain.Entities;
using Visura.infrastructure.Persistence.Context;

namespace Visura.infrastructure.Persistence.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly VisuraDbContext _context;

        public UsuarioRepository(VisuraDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ObterUsuario(Guid id)
        {

            return await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario> CriarUsuarioAsync(Usuario usuario)
        {

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario> AtualizarUsuarioAsync(Guid id, Usuario usuario)
        {
            var usuarioEvento = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioEvento == null)
                return null;

            usuarioEvento.NomeUsuario = !string.IsNullOrWhiteSpace(usuario.NomeUsuario) ? usuario.NomeUsuario : usuarioEvento.NomeUsuario;
            usuarioEvento.Nome = !string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : usuarioEvento.Nome;
            usuarioEvento.Email = !string.IsNullOrWhiteSpace(usuario.Email) ? usuario.Email : usuarioEvento.Email;

            await _context.SaveChangesAsync();

            return usuarioEvento;
        }

        public async Task<bool> DeletarUsuarioAsync(Guid id)
        {

            var usuarioEvento = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioEvento == null)
                return false;

            _context.Usuarios.Remove(usuarioEvento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AtualizarSenha(Guid id, string novaSenhaHash)
        {
            var usuario = await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return false;

            usuario.SenhaHash = novaSenhaHash;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Usuario> BuscarEmail(string email)
        {

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email.Trim());

            return usuario;

        }
    }
}
