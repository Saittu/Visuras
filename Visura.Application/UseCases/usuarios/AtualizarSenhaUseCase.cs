using Visura.Application.DTOs;
using Visura.Application.Interfaces;
using Visura.Application.Interfaces.Services;

namespace Visura.Application.UseCases.usuarios
{
    public class AtualizarSenhaUseCase
    {
        private readonly IUsuarioRepository _repository;

        private readonly IPasswordHasher _passwordHasher;

        public AtualizarSenhaUseCase(IUsuarioRepository repository, IPasswordHasher passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        public async Task AtualizarSenhaAsync(Guid id, UsuarioSenhaDTO usuarioSenhaDTO)
        {
            var usuario = await _repository.ObterUsuario(id);

            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            var senhaValida = _passwordHasher.Verify(usuarioSenhaDTO.SenhaAtual, usuario.SenhaHash);

            if (!senhaValida)
                throw new UnauthorizedAccessException("Senha atual incorreta.");

            var novaSenhaHash = _passwordHasher.Hash(usuarioSenhaDTO.NovaSenha);

            var senhaAtualizada = await _repository.AtualizarSenha(id, novaSenhaHash);

            if (!senhaAtualizada)
                throw new InvalidOperationException("Não foi possível atualizar a senha.");
        }
    }
}
