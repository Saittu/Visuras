using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Domain.Entities;

namespace Visura.Application.UseCases.usuarios.Usuarios
{
    public class CriarUsuarioUseCase
    {
        private readonly IUsuarioRepository _repository;

        public CriarUsuarioUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<UsuarioCriacaoDTO> CriarUsuario(UsuarioCriacaoDTO usuarioDTO) 
        { 
            var usuario = new Usuario
            {
                NomeUsuario = usuarioDTO.NomeUsuario,
                Nome = usuarioDTO.Nome,
                Email = usuarioDTO.Email,
                SenhaHash = usuarioDTO.Senha
            };

            var createdUsuario = await _repository.CriarUsuarioAsync(usuario);
            return new UsuarioCriacaoDTO
            {
                NomeUsuario = createdUsuario.NomeUsuario,
                Nome = createdUsuario.Nome,
                Email = createdUsuario.Email,
            };
        }
    }
}
