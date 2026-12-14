using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Domain.Entities;

namespace Visura.Application.UseCases.usuarios
{
    public class AtualizarUsuarioUseCase
    {
        private readonly IUsuarioRepository _repository;

        public AtualizarUsuarioUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<UsuarioCriacaoDTO> AtualizarUsuarioAsync(Guid id, UsuarioCriacaoDTO usuarioDTO)
        {
            var usuario = new Usuario
            {
                NomeUsuario = usuarioDTO.NomeUsuario,
                Nome = usuarioDTO.Nome,
                Email = usuarioDTO.Email,
            };

            var updatedUsuario = await _repository.AtualizarUsuarioAsync(id, usuario);

            if(updatedUsuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            return new UsuarioCriacaoDTO
            {
                NomeUsuario = updatedUsuario.NomeUsuario,
                Nome = updatedUsuario.Nome,
                Email = updatedUsuario.Email,
            };
        }
    }
}
