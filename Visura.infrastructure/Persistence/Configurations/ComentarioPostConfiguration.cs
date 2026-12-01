using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class ComentarioPostConfiguration : IEntityTypeConfiguration<ComentariosPost>
{
    public void Configure(EntityTypeBuilder<ComentariosPost> builder)
    {
        builder.ToTable("comentarios_post");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(c => c.PostId)
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(c => c.ComentarioPaiId)
            .HasColumnName("comentario_pai_id");

        builder.Property(c => c.TextoComentario)
            .HasColumnName("texto_comentario")
            .IsRequired();

        builder.Property(c => c.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.Property(c => c.DataAtualizacao)
            .HasColumnName("data_atualizacao")
            .IsRequired();

        builder.HasOne(c => c.Usuario)
            .WithMany(u => u.Comentarios)
            .HasForeignKey(c => c.UsuarioId);

        builder.HasOne(c => c.Post)
            .WithMany(p => p.Comentarios)
            .HasForeignKey(c => c.PostId);

        builder.HasOne(c => c.ComentarioPai)
            .WithMany(c => c.Respostas)
            .HasForeignKey(c => c.ComentarioPaiId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.UsuarioId })
            .HasDatabaseName("ix_comentarios_post_usuarios");

        builder.HasIndex(c => c.PostId)
            .HasDatabaseName("ix_comentarios_post_posts");
    }
}