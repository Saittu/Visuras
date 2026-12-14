using System;
using System.Collections.Generic;
using System.Text;
using Visura.Application.Interfaces;

namespace Visura.Application.UseCases.usuarios
{
    public class DeleteUseCase
    {
        private readonly IUsuarioRepository _repository;

        public DeleteUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task DeleteUsuario(Guid id)
        {
            var deletado = await _repository.DeletarUsuarioAsync(id);

            if (!deletado)
                throw new KeyNotFoundException("Usuário não encontrado.");
        }
    }
}
