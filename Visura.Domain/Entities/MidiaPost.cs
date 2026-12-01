using System;
using System.Collections.Generic;
using System.Text;

namespace Visura.Domain.Entities
{
    public class MidiaPost
    {
        public Guid Id { get; set; }

        public Guid PostId { get; set; }

        public string CaminhoArquivo { get; set; } = string.Empty;

        public string TipoMime { get; set; } = string.Empty;

        public int Ordem { get; set; }

        public DateTimeOffset DataCriacao { get; set; }

        public Post Post { get; set; } = null!;
    }
}
