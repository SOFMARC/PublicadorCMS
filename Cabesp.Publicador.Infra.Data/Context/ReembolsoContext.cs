using Cabesp.Publicador.Domain.Entities;
using Cabesp.Publicador.Infra.Data.Mappings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.Data.Context
{
    public class ReembolsoContext : DbContext
    {
        public ReembolsoContext(DbContextOptions<ReembolsoContext> options)
            : base(options)
        { }

        public DbSet<ParametroSistema> Parametrosistemas { get; set; } // ParametroSistema
        public DbSet<Pedido> Pedidos { get; set; } // Pedido
        public DbSet<Recibo> Recibos { get; set; } // Recibo
        public DbSet<Sessao> Sessoes { get; set; } // Sessao
        public DbSet<Usuario> Usuarios { get; set; } // Usuario


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ParametroSistemaMap());
            modelBuilder.ApplyConfiguration(new PedidoMap());
            modelBuilder.ApplyConfiguration(new ReciboMap());
            modelBuilder.ApplyConfiguration(new SessaoMap());
            modelBuilder.ApplyConfiguration(new UsuarioMap());

            base.OnModelCreating(modelBuilder);
        }    
    }
}
