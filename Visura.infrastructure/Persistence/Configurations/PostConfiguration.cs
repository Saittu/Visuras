using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.ToTable("posts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(p => p.TextoPost)
            .HasColumnName("texto_post");

        builder.Property(p => p.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.Property(p => p.DataAtualizacao)
            .HasColumnName("data_atualizacao")
            .IsRequired();

        builder.HasOne(p => p.Usuario)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.UsuarioId);

        builder.HasMany(p => p.Midias)
            .WithOne(m => m.Post)
            .HasForeignKey(m => m.PostId);

        builder.HasMany(p => p.Comentarios)
            .WithOne(c => c.Post)
            .HasForeignKey(c => c.PostId);

        builder.HasMany(p => p.Reacoes)
            .WithOne(r => r.Post)
            .HasForeignKey(r => r.PostId);

        builder.HasMany(p => p.Salvos)
            .WithOne(s => s.Post)
            .HasForeignKey(s => s.PostId);

        builder.HasIndex(p => new { p.UsuarioId, p.DataCriacao })
            .IsDescending(false, true)
            .HasDatabaseName("ix_posts_usuario_data");

        builder.HasIndex(p => p.UsuarioId)
            .HasDatabaseName("ix_posts_usuario_id");
    }
}