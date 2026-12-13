using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Visura.Application.DTOs;
using Visura.Application.UseCases.Auth;
using Visura.Application.UseCases.usuarios;
using Visura.Domain.Entities;

namespace Visura.API.Controllers
{

    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly ConsultarUsuariosUseCase _consultarUsuariosUseCase;
        private readonly CriarUsuarioUseCase _criarUsuarioUseCase;
        private readonly AtualizarUsuarioUseCase _atualizarUsuarioUseCase;
        private readonly DeleteUseCase _deleteUseCase;

        private readonly LoginUseCase _loginUseCase;

        private readonly AtualizarSenhaUseCase _atualizarSenhaUseCase;
                    
        public UsuarioController(ConsultarUsuariosUseCase consultarUsuariosUseCase, 
                                 CriarUsuarioUseCase criarUsuarioUseCase, 
                                 AtualizarUsuarioUseCase atualizarUsuarioUseCase, 
                                 DeleteUseCase deleteUseCase,
                                 AtualizarSenhaUseCase atualizarSenhaUseCase,
                                 LoginUseCase loginUseCase)
        {
            _consultarUsuariosUseCase = consultarUsuariosUseCase;
            _criarUsuarioUseCase = criarUsuarioUseCase;
            _atualizarUsuarioUseCase = atualizarUsuarioUseCase;
            _deleteUseCase = deleteUseCase;
            _atualizarSenhaUseCase = atualizarSenhaUseCase;
            _loginUseCase = loginUseCase;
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

        [Authorize]
        [HttpPatch("senha")]
        public async Task<IActionResult> UpdatePassword([FromBody] UsuarioSenhaDTO usuarioSenhaDTO)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (usuarioId == null)
                return Unauthorized();

            await _atualizarSenhaUseCase.AtualizarSenhaAsync(Guid.Parse(usuarioId), usuarioSenhaDTO);

            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("/login")]
        public async Task<IActionResult> GetUser([FromBody] LoginRequestDTO loginDTO)
        {
            var usuarios = await _loginUseCase.Login(loginDTO);

            if (usuarios == null)
                return NotFound();

            return Ok(usuarios);
        }

    }
}
