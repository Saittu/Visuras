using Microsoft.AspNetCore.Mvc;
using Visura.Application.DTOs;
using Visura.Application.UseCases.usuarios.ListarUsuarios;
using Visura.Application.UseCases.usuarios.Usuarios;

namespace Visura.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly ConsultarUsuariosUseCase _consultarUsuariosUseCase;
        private readonly CriarUsuarioUseCase _criarUsuarioUseCase;
        private readonly AtualizarUsuarioUseCase _atualizarUsuarioUseCase;
        private readonly DeleteUseCase _deleteUseCase;

        public UsuarioController(ConsultarUsuariosUseCase consultarUsuariosUseCase, CriarUsuarioUseCase criarUsuarioUseCase, AtualizarUsuarioUseCase atualizarUsuarioUseCase, DeleteUseCase deleteUseCase)
        {
            _consultarUsuariosUseCase = consultarUsuariosUseCase;
            _criarUsuarioUseCase = criarUsuarioUseCase;
            _atualizarUsuarioUseCase = atualizarUsuarioUseCase;
            _deleteUseCase = deleteUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var usuarios = await _consultarUsuariosUseCase.ExecutarAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById([FromRoute] Guid id)
        {
            var usuario = await _consultarUsuariosUseCase.ConsultarUsuarioAsync(id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> CreatedUser([FromBody] UsuarioCriacaoDTO usuarioDTO)
        {
            var criarUsuario = await _criarUsuarioUseCase.CriarUsuario(usuarioDTO);
            return CreatedAtAction(nameof(GetAllUsers), new { id = criarUsuario.NomeUsuario }, criarUsuario);
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id ,[FromBody]UsuarioCriacaoDTO usuarioDTO)
        {
            var atualizarUsuario = await _atualizarUsuarioUseCase.AtualizarUsuarioAsync(id, usuarioDTO);
            return CreatedAtAction(nameof(GetAllUsers), new { id = atualizarUsuario.NomeUsuario }, atualizarUsuario);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            _deleteUseCase.DeleteUsuario(id);
            return NoContent();
        }

    }
}
