using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;

namespace Visura.Application.UseCases.usuarios.ListarUsuarios
{
    public class ConsultarUsuariosUseCase
    {
        private readonly IUsuarioRepository _repository;

        public ConsultarUsuariosUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<UsuarioDTO>> ExecutarAsync()
        {
            var usuarios = await _repository.ObterTodosAsync();

            return usuarios.Select(u => new UsuarioDTO
            {
                Id = u.Id,
                Nome = u.Nome,
                NomeUsuario = u.NomeUsuario,
                Email = u.Email
            }).ToList();
        }


        public async Task<UsuarioDTO> ConsultarUsuarioAsync(Guid id)
        {
            var usuario = await _repository.ObterUsuario(id);

            if (usuario == null)
                return null;

            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                NomeUsuario = usuario.NomeUsuario,
                Email = usuario.Email
            };
        }

    }
}
