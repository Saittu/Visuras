using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Domain.Entities;

namespace Visura.Application.Interfaces
{
    public interface IUsuarioRepository
    {
        public Task<List<Usuario>> ObterTodosAsync();

        public Task<Usuario> ObterUsuario(Guid id);

        public Task<Usuario> CriarUsuarioAsync(Usuario usuario);

        public Task<Usuario> AtualizarUsuarioAsync(Guid id,Usuario usuario);

        public void AtualizarSenha(Guid id, UsuarioSenhaDTO usuarioSenhaDTO);

        public void DeletarUsuarioAsync(Guid id);

        public Task<Usuario> BuscarEmail(string email);
    }
}
