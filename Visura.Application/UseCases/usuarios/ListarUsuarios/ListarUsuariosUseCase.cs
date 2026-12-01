using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.DTOs;
using Visura.Application.Interfaces;

namespace Visura.Application.UseCases.usuarios.ListarUsuarios
{
    public class ListarUsuariosUseCase
    {
        private readonly IUsuarioRepository _repository;

        public ListarUsuariosUseCase(IUsuarioRepository repository)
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

    }
}
