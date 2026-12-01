using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Domain.Entities
{
    public class Perfil
    {
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }

        public string? Biografia { get; set; } 

        public string? FotoPerfil { get; set; } 

        public string? FotoCapa { get; set; } 

        public string? Site { get; set; } 

        public string? Localizacao { get; set; } 

        public bool PerfilPrivado { get; set; }

        public DateTimeOffset DataCriacao { get; set; }

        public DateTimeOffset DataAtualizacao { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}
