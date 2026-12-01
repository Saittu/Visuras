using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class ReacaoPostConfiguration : IEntityTypeConfiguration<ReacaoPost>
{
    public void Configure(EntityTypeBuilder<ReacaoPost> builder)
    {
        builder.ToTable("reacoes_post");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id");

        builder.Property(r => r.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(r => r.PostId)
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(r => r.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.HasOne(r => r.Usuario)
            .WithMany(u => u.Reacoes)
            .HasForeignKey(r => r.UsuarioId);

        builder.HasOne(r => r.Post)
            .WithMany(p => p.Reacoes)
            .HasForeignKey(r => r.PostId);

        builder.HasIndex(r => new { r.UsuarioId, r.PostId })
            .IsUnique()
            .HasDatabaseName("uq_reacoes_post_usuario");

        builder.HasIndex(r => r.PostId)
            .HasDatabaseName("ix_reacoes_post_posts");

        builder.HasIndex(r => r.UsuarioId)
            .HasDatabaseName("ix_reacoes_post_usuarios");
    }
}