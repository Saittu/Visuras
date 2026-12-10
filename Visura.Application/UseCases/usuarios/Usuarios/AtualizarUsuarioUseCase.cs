using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Domain.Entities;

namespace Visura.Application.UseCases.usuarios.Usuarios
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
                Id = id,
                NomeUsuario = usuarioDTO.NomeUsuario,
                Nome = usuarioDTO.Nome,
                Email = usuarioDTO.Email,
                SenhaHash = usuarioDTO.Senha
            };
            var updatedUsuario = await _repository.AtualizarUsuarioAsync(id, usuario);
            return new UsuarioCriacaoDTO
            {
                NomeUsuario = updatedUsuario.NomeUsuario,
                Nome = updatedUsuario.Nome,
                Email = updatedUsuario.Email,
                Senha = updatedUsuario.SenhaHash
            };
        }
    }
}
