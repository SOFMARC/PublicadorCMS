using Cabesp.Publicador.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Mappings
{
    public class SessaoMap : IEntityTypeConfiguration<Sessao>
    {
        public void Configure(EntityTypeBuilder<Sessao> entity)
        {
            entity.ToTable("Sessao");
            entity.Property(e => e.SessaoId).ValueGeneratedNever();

            entity.Property(e => e.Criado).HasColumnType("datetime");

            entity.Property(e => e.Data).HasColumnType("datetime");

            entity.Property(e => e.Modificado).HasColumnType("datetime");

            entity.Property(e => e.SpCriadoPor)
                .HasColumnName("SP_CriadoPor")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.SpModificadoPor)
                .HasColumnName("SP_ModificadoPor")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Usuario_CriadoPor)
                .WithMany(p => p.Sessoes_CriadoPor)
                .HasForeignKey(d => d.CriadoPor)
                .HasConstraintName("FK_Sessao_CriadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Usuario_ModificadoPor)
                .WithMany(p => p.Sessoes_ModificadoPor)
                .HasForeignKey(d => d.ModificadoPor)
                .HasConstraintName("FK_Sessao_ModificadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Recibo)
                .WithMany(p => p.Sessoes_ReciboId)
                .HasForeignKey(d => d.ReciboId)
                .HasConstraintName("FK_Sessao_ReciboId_Recebo_ReciboId");
        }
    }
}
