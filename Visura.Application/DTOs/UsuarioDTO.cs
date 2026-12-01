using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Application.DTOs
{
    public class UsuarioDTO
    {
        public Guid Id { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

    }
}
