using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class MidiaPostConfiguration : IEntityTypeConfiguration<MidiaPost>
{
    public void Configure(EntityTypeBuilder<MidiaPost> builder)
    {
        builder.ToTable("midias_posts");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("id");

        builder.Property(m => m.PostId)
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(m => m.CaminhoArquivo)
            .HasColumnName("caminho_arquivo")
            .IsRequired();

        builder.Property(m => m.TipoMime)
            .HasColumnName("tipo_mime")
            .IsRequired();

        builder.Property(m => m.Ordem)
            .HasColumnName("ordem")
            .IsRequired();

        builder.Property(m => m.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.HasOne(m => m.Post)
            .WithMany(p => p.Midias)
            .HasForeignKey(m => m.PostId);

        builder.HasIndex(m => new { m.PostId, m.Ordem })
            .IsUnique()
            .HasDatabaseName("uq_midias_posts_ordem");

        builder.HasIndex(m => m.PostId)
            .HasDatabaseName("ix_midias_posts_post_id");

        builder.ToTable(m => 
            m.HasCheckConstraint("ck_midias_posts_ordem", "[ordem] >= 0")
        );
    }
}