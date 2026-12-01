namespace Visura.Domain.Entities
{
    public class Post
    {
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }

        public string? TextoPost { get; set; }

        public DateTimeOffset DataCriacao { get; set; }

        public DateTimeOffset DataAtualizacao { get; set; }

        public Usuario Usuario { get; set; } = null;

        public ICollection<MidiaPost> Midias { get; set; } = new List<MidiaPost>();

        public ICollection<ComentariosPost> Comentarios { get; set; } = new List<ComentariosPost>();

        public ICollection<ReacaoPost> Reacoes { get; set; } = new List<ReacaoPost>();

        public ICollection<PostSalvo> Salvos { get; set; } = new List<PostSalvo>();
    }
}
