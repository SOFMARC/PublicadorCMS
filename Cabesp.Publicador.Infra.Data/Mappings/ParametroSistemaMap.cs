using Cabesp.Publicador.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Mappings
{
    public class ParametroSistemaMap : IEntityTypeConfiguration<ParametroSistema>
    {
        public void Configure(EntityTypeBuilder<ParametroSistema> entity)
        {
            entity.ToTable("ParametroSistema");
            entity.Property(e => e.ParametroSistemaId).ValueGeneratedNever();

            entity.Property(e => e.Criado).HasColumnType("datetime");

            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Modificado).HasColumnType("datetime");

            entity.Property(e => e.SpCriadoPor)
                .HasColumnName("SP_CriadoPor")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.SpModificadoPor)
                .HasColumnName("SP_ModificadoPor")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Valor)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Usuario_CriadoPor)
                .WithMany(p => p.Parametrosistemas_CriadoPor)
                .HasForeignKey(d => d.CriadoPor)
                .HasConstraintName("FK_ParametroSistema_CriadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Usuario_ModificadoPor)
                .WithMany(p => p.Parametrosistemas_ModificadoPor)
                .HasForeignKey(d => d.ModificadoPor)
                .HasConstraintName("FK_ParametroSistema_ModificadoPor_Usuario_UsuarioId");
        }
    }
}
