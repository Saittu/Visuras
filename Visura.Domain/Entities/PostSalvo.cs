using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Domain.Entities
{
    public class PostSalvo
    {
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }

        public Guid PostId { get; set; }

        public DateTimeOffset DataCriacao { get; set; }

        public Usuario Usuario { get; set; } = null;

        public Post Post { get; set; } = null;
    }
}
