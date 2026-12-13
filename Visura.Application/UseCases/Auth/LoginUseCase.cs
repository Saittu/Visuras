using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Application.Interfaces.Services;
using Visura.Domain.Entities;

namespace Visura.Application.UseCases.Auth
{
    public class LoginUseCase 
    {
        private readonly IUsuarioRepository _repository;

        private readonly IPasswordHasher _passwordHasher;

        private readonly ITokenService _tokenService;

        public LoginUseCase(IUsuarioRepository repository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }
        public async Task<LoginResponseDTO> Login(LoginRequestDTO loginDTO)
        {
            var usuario = await _repository.BuscarEmail(loginDTO.Email);

            if (usuario == null)
                throw new Exception("Email ou senha inválidos.");

            var senhaValida = _passwordHasher.Verify(loginDTO.Senha, usuario.SenhaHash);

            if(!senhaValida)
                throw new Exception("Email ou senha inválidos.");

            var token = _tokenService.GenerateToken(usuario);

            return new LoginResponseDTO
            {
                Usuario = new UsuarioDTO
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    NomeUsuario = usuario.NomeUsuario,
                    Email = usuario.Email
                },
                Token = token
            };

        }
    }
}
