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

            var verifyPassword = _passwordHasher.Verify(usuarioSenhaDTO.SenhaAtual, usuario.SenhaHash);

            if (!verifyPassword)
                throw new Exception("Senha incorreta!");

            var novaSenhaHash = _passwordHasher.Hash(usuarioSenhaDTO.NovaSenha);

            usuarioSenhaDTO.NovaSenha = novaSenhaHash;

            _repository.AtualizarSenha(id, usuarioSenhaDTO);
        }
    }
}
