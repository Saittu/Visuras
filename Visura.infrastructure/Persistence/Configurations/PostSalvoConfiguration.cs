using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class PostSalvoConfiguration : IEntityTypeConfiguration<PostSalvo>
{
    public void Configure(EntityTypeBuilder<PostSalvo> builder)
    {
        builder.ToTable("posts_salvos");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(s => s.PostId)
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(s => s.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.HasOne(s => s.Usuario)
            .WithMany(u => u.PostsSalvos)
            .HasForeignKey(s => s.UsuarioId);

        builder.HasOne(s => s.Post)
            .WithMany(p => p.Salvos)
            .HasForeignKey(s => s.PostId);

        builder.HasIndex(s => new { s.UsuarioId, s.PostId })
            .IsUnique()
            .HasDatabaseName("uq_posts_salvos");

        builder.HasIndex(s => s.PostId)
            .HasDatabaseName("ix_posts_salvos_post_id");

        builder.HasIndex(s => s.UsuarioId)
            .HasDatabaseName("ix_posts_salvos_usuario_id");
    }
}