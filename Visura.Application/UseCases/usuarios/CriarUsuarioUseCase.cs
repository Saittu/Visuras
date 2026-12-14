using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Application.Interfaces.Services;
using Visura.Domain.Entities;

namespace Visura.Application.UseCases.usuarios
{
    public class CriarUsuarioUseCase
    {
        private readonly IUsuarioRepository _repository;
        private readonly IPasswordHasher _passwordHasher;

        public CriarUsuarioUseCase(IUsuarioRepository repository, IPasswordHasher passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UsuarioDTO> CriarUsuario(UsuarioCriacaoDTO usuarioDTO)
        {
            var usuarioExistente = await _repository.BuscarEmail(usuarioDTO.Email);

            if (usuarioExistente != null)
                throw new InvalidOperationException("E-mail já cadastrado.");

            var senhaHash = _passwordHasher.Hash(usuarioDTO.Senha);

            var usuario = new Usuario
            {
                NomeUsuario = usuarioDTO.NomeUsuario,
                Nome = usuarioDTO.Nome,
                Email = usuarioDTO.Email.Trim().ToLowerInvariant(),
                SenhaHash = senhaHash
            };

            var createdUsuario = await _repository.CriarUsuarioAsync(usuario);

            return new UsuarioDTO
            {
                Id = createdUsuario.Id,
                NomeUsuario = createdUsuario.NomeUsuario,
                Nome = createdUsuario.Nome,
                Email = createdUsuario.Email
            };
        }
    }
}
