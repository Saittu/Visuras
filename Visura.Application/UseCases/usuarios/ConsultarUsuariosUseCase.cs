using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;

namespace Visura.Application.UseCases.usuarios
{
    public class ConsultarUsuariosUseCase
    {
        private readonly IUsuarioRepository _repository;

        public ConsultarUsuariosUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }


        public async Task<UsuarioDTO> ConsultarUsuarioAsync(Guid id)
        {
            var usuario = await _repository.ObterUsuario(id);

            if (usuario == null)
                return NotFound();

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
