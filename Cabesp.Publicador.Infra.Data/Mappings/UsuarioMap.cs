using Cabesp.Publicador.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Mappings
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> entity)
        {
            entity.ToTable("Usuario");
            entity.Property(e => e.UsuarioId).ValueGeneratedNever();
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false);
        }
    }
}
