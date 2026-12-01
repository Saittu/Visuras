using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Visura.Domain.Entities;

namespace Visura.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("id");

        builder.Property(u => u.NomeUsuario)
            .HasColumnName("usuario")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(u => u.Nome)
            .HasColumnName("nome")
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .IsRequired();

        builder.Property(u => u.SenhaHash)
            .HasColumnName("senha_hash")
            .IsRequired();

        builder.Property(u => u.Ativo)
            .HasColumnName("ativo")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(u => u.EmailConfirmado)
            .HasColumnName("email_confirmado")
            .IsRequired();

        builder.Property(u => u.DataCriacao)
            .HasColumnName("data_criacao")
            .IsRequired();

        builder.Property(u => u.DataAtualizacao)
            .HasColumnName("data_atualizacao");

        builder.HasOne(u => u.Perfil)
            .WithOne(p => p.Usuario)
            .HasForeignKey<Perfil>(p => p.UsuarioId);

        builder.HasMany(u => u.Posts)
            .WithOne(p => p.Usuario)
            .HasForeignKey(p => p.UsuarioId);

       builder.HasIndex(u => u.Email)
           .HasDatabaseName("ux_usuarios_email");

        builder.HasIndex(u => u.NomeUsuario)
            .HasDatabaseName("ux_usuarios_usuario");
    }
}