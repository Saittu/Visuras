namespace Visura.Domain.Entities
{
    public class ComentariosPost
    {
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }

        public Guid PostId { get; set; }

        public Guid? ComentarioPaiId { get; set; }

        public string TextoComentario { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; }

        public DateTime DataAtualizacao { get; set; }

        public Usuario Usuario { get; set; } = null!;

        public Post Post { get; set; } = null!;

        public ComentariosPost? ComentarioPai { get; set; }

        public ICollection<ComentariosPost> Respostas { get; set; } = new List<ComentariosPost>();
    }
}
