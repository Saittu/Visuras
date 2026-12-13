using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Application.DTOs
{
    public class LoginResponseDTO
    {
        public UsuarioDTO Usuario { get; set; }

        public string Token { get; set; }
    }
}
