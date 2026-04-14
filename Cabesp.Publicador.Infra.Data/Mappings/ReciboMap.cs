using Cabesp.Publicador.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Mappings
{
    public class ReciboMap : IEntityTypeConfiguration<Recibo>
    {
        public void Configure(EntityTypeBuilder<Recibo> entity)
        {
            entity.ToTable("Recibo");
            entity.Property(e => e.ReciboId).ValueGeneratedNever();

            entity.Property(e => e.Autorizacao)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Beneficiario)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.BeneficiarioCpf)
                .HasColumnName("BeneficiarioCPF")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.BeneficiarioHandle)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Cbos)
                .HasColumnName("CBOS")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.CbosCodigo)
                .HasColumnName("CBOSCodigo")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.CbosHandle)
                .HasColumnName("CBOSHandle")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Criado).HasColumnType("datetime");

            entity.Property(e => e.DataAtendimento).HasColumnType("datetime");

            entity.Property(e => e.DataPagamento).HasColumnType("datetime");

            entity.Property(e => e.DataPrevisaoPagamento).HasColumnType("datetime");

            entity.Property(e => e.Evento)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.EventoEstrutura)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.EventoHandle)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Guia)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Modificado).HasColumnType("datetime");

            entity.Property(e => e.MotivoDevolucao)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Peg)
                .HasColumnName("PEG")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Prestador)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorCidade)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorCpfcnpj)
                .HasColumnName("PrestadorCPFCNPJ")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorHandle)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorNumeroConselho)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorSexo)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorTipoConselho)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.PrestadorUf)
                .HasColumnName("PrestadorUF")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Recibo_)
                .HasColumnName("Recibo")
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.ReciboData).HasColumnType("datetime");

            entity.Property(e => e.Situacao)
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

            entity.Property(e => e.TipoReembolso)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Usuario_CriadoPor)
                .WithMany(p => p.Recibos_CriadoPor)
                .HasForeignKey(d => d.CriadoPor)
                .HasConstraintName("FK_Processo_CriadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Usuario_ModificadoPor)
                .WithMany(p => p.Recibos_ModificadoPor)
                .HasForeignKey(d => d.ModificadoPor)
                .HasConstraintName("FK_Processo_ModificadoPor_Usuario_UsuarioId");

            entity.HasOne(d => d.Pedido)
                .WithMany(p => p.Recibos)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_Recibo_PedidoId_Pedido_PedidoId");
        }
    }
}
