using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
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

        public async Task<List<Usuario>> ObterTodosAsync()
        {
            return await _context.Usuarios.AsNoTracking().ToListAsync();
        }

        public Task<Usuario> ObterUsuario(Guid id)
        {
            return _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }

        public Task<Usuario> AtualizarSenha(Guid id)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
                return null;

            _context.SaveChangesAsync();

            return Task.FromResult(usuario);
        }

        public async Task<Usuario> CriarUsuarioAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario> AtualizarUsuarioAsync(Guid id, Usuario usuario)
        {
            var usuarioEvento = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioEvento == null)
                return null;

            usuarioEvento.NomeUsuario = !string.IsNullOrWhiteSpace(usuario.NomeUsuario) ? usuario.NomeUsuario : usuarioEvento.NomeUsuario;
            usuarioEvento.Nome = !string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : usuarioEvento.Nome;
            usuarioEvento.Email = !string.IsNullOrWhiteSpace(usuario.Email) ? usuario.Email : usuarioEvento.Email;

            await _context.SaveChangesAsync();

            return usuario;
        }

        public void DeletarUsuarioAsync(Guid id)
        {
            var usuarioEvento = _context.Usuarios.FirstOrDefault(u => u.Id == id);

            if (usuarioEvento == null)
                return;

            _context.Usuarios.Remove(usuarioEvento);
            _context.SaveChangesAsync();
        }

        public void AtualizarSenha(Guid id, UsuarioSenhaDTO usuarioSenhaDTO)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
                return;

            usuario.SenhaHash = usuarioSenhaDTO.NovaSenha;

            _context.SaveChangesAsync();
        }

        public Task<Usuario> BuscarEmail(string email)
        {
            return _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email.Trim());
        }
    }
}
