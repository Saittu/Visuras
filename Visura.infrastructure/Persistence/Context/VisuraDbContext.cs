using Microsoft.EntityFrameworkCore;
using Visura.Domain.Entities;

namespace Visura.infrastructure.Persistence.Context;

public class VisuraDbContext : DbContext
{
    public VisuraDbContext(DbContextOptions<VisuraDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<MidiaPost> MidiasPosts => Set<MidiaPost>();
    public DbSet<ComentariosPost> ComentariosPosts => Set<ComentariosPost>();
    public DbSet<ReacaoPost> ReacoesPosts => Set<ReacaoPost>();
    public DbSet<PostSalvo> PostsSalvos => Set<PostSalvo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(VisuraDbContext).Assembly
        );
    }
}