using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.Interfaces;

namespace Visura.Application.UseCases.usuarios.Usuarios
{
    public class DeleteUseCase
    {
        private readonly IUsuarioRepository _repository;

        public DeleteUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public void DeleteUsuario(Guid id)
        {
            _repository.DeletarUsuarioAsync(id);
        }
    }
}
