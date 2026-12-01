namespace Visura.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; }

        public string NomeUsuario { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string SenhaHash { get; set; } = string.Empty;

        public bool Ativo { get; set; }

        public bool EmailConfirmado { get; set; }

        public DateTimeOffset DataCriacao { get; set; }

        public DateTimeOffset DataAtualizacao { get; set; }

        public Perfil Perfil { get; set; } = null!;

        public ICollection<Post> Posts { get; set; } = new List<Post>();

        public ICollection<ReacaoPost> Reacoes { get; set; } = new List<ReacaoPost>();

        public ICollection<PostSalvo> PostsSalvos { get; set; } = new List<PostSalvo>();

        public ICollection<ComentariosPost> Comentarios { get; set; } = new List<ComentariosPost>();
    }
}
