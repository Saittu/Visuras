using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("perfis");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(p => p.Biografia)
            .HasColumnName("biografia");

        builder.Property(p => p.FotoPerfil)
            .HasColumnName("foto_perfil");

        builder.Property(p => p.FotoCapa)
            .HasColumnName("foto_capa");

        builder.Property(p => p.Site)
            .HasColumnName("site");

        builder.Property(p => p.Localizacao)
            .HasColumnName("localizacao");

        builder.Property(p => p.PerfilPrivado)
            .HasColumnName("perfil_privado")
            .IsRequired();

        builder.Property(p => p.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.Property(p => p.DataAtualizacao)
            .HasColumnName("data_atualizacao")
            .IsRequired();

        builder.HasOne(p => p.Usuario)
            .WithOne(u => u.Perfil)
            .HasForeignKey<Perfil>(p => p.UsuarioId);

        builder.HasIndex(p => p.UsuarioId)
            .IsUnique()
            .HasDatabaseName("ux_perfis_usuario_id_key");
    }
}