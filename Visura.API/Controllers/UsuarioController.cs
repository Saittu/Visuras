using Microsoft.AspNetCore.Mvc;
using Visura.Application.UseCases.usuarios.ListarUsuarios;

namespace Visura.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly ListarUsuariosUseCase _listarUsuariosUseCase;

        public UsuarioController(ListarUsuariosUseCase listarUsuariosUseCase)
        {
            _listarUsuariosUseCase = listarUsuariosUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var usuarios = await _listarUsuariosUseCase.ExecutarAsync();
            return Ok(usuarios);
        }


    }
}
