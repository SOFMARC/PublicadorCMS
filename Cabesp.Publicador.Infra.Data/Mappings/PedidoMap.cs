using Cabesp.Publicador.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Mappings
{
    public class PedidoMap : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> entity)
        {
            entity.ToTable("Pedido");
            entity.Property(e => e.PedidoId).ValueGeneratedNever();

            entity.Property(e => e.Beneficiario)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.BeneficiarioCelular)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.BeneficiarioCpf)
                .HasColumnName("BeneficiarioCPF")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.BeneficiarioEmail)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Origem)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Protocolo)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.SpCriadoPor)
                .HasColumnName("SP_CriadoPor")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.SpModificadoPor)
                .HasColumnName("SP_ModificadoPor")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Usuario_CriadoPor)
                .WithMany(p => p.Pedidos_CriadoPor)
                .HasForeignKey(d => d.CriadoPor)
                .HasConstraintName("FK_Pedido_CriadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Usuario_ModificadoPor)
                .WithMany(p => p.Pedidos_ModificadoPor)
                .HasForeignKey(d => d.ModificadoPor)
                .HasConstraintName("FK_Pedido_ModificadoPor_Usuario_UsuarioId");

        }
    }
}
