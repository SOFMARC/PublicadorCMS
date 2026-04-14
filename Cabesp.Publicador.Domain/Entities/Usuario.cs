using System;
using System.Collections.Generic;

namespace Cabesp.Publicador.Domain.Entities
{
    public class Usuario
    {
        public int UsuarioId { get;  set; }
        public string Nome { get;  set; }
        public string Email { get;  set; }
        public string? Telefone { get;  set; }
        public string Senha { get; set; }        
        public string? Cargo { get;  set; }
        public bool Ativo { get;  set; }
        public DateTime DataCriacao { get;  set; }
        public DateTime? DataUltimoLogin { get;  set; }

        // Navigation Properties - Sistema antigo
        public virtual ICollection<ParametroSistema> Parametrosistemas_CriadoPor { get; set; }
        public virtual ICollection<ParametroSistema> Parametrosistemas_ModificadoPor { get; set; }
        public virtual ICollection<Pedido> Pedidos_CriadoPor { get; set; }
        public virtual ICollection<Pedido> Pedidos_ModificadoPor { get; set; }
        public virtual ICollection<Recibo> Recibos_CriadoPor { get; set; }
        public virtual ICollection<Recibo> Recibos_ModificadoPor { get; set; }
        public virtual ICollection<Sessao> Sessoes_CriadoPor { get; set; }
        public virtual ICollection<Sessao> Sessoes_ModificadoPor { get; set; }

        // Navigation Properties - Sistema de Publicação
        public virtual ICollection<Publicacao> PublicacoesCriadas { get; set; }
        public virtual ICollection<Publicacao> PublicacoesModificadas { get; set; }
        public virtual ICollection<Banner> BannersCriados { get; set; }
        public virtual ICollection<Banner> BannersModificados { get; set; }
        public virtual ICollection<Imagem> ImagensUpload { get; set; }
        public virtual ICollection<EmailEnviado> EmailsEnviados { get; set; }

        public Usuario()
        {
            // Sistema antigo
            Pedidos_CriadoPor = new List<Pedido>();
            Pedidos_ModificadoPor = new List<Pedido>();
            Recibos_CriadoPor = new List<Recibo>();
            Recibos_ModificadoPor = new List<Recibo>();
            Parametrosistemas_CriadoPor = new List<ParametroSistema>();
            Parametrosistemas_ModificadoPor = new List<ParametroSistema>();
            Sessoes_CriadoPor = new List<Sessao>();
            Sessoes_ModificadoPor = new List<Sessao>();

            // Sistema de publicação
            PublicacoesCriadas = new List<Publicacao>();
            PublicacoesModificadas = new List<Publicacao>();
            BannersCriados = new List<Banner>();
            BannersModificados = new List<Banner>();
            ImagensUpload = new List<Imagem>();
            EmailsEnviados = new List<EmailEnviado>();
        }

        public Usuario(string nome, string email)
        {
            Nome = nome;
            Email = email;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;

            // Sistema antigo
            Pedidos_CriadoPor = new List<Pedido>();
            Pedidos_ModificadoPor = new List<Pedido>();
            Recibos_CriadoPor = new List<Recibo>();
            Recibos_ModificadoPor = new List<Recibo>();
            Parametrosistemas_CriadoPor = new List<ParametroSistema>();
            Parametrosistemas_ModificadoPor = new List<ParametroSistema>();
            Sessoes_CriadoPor = new List<Sessao>();
            Sessoes_ModificadoPor = new List<Sessao>();

            // Sistema de publicação
            PublicacoesCriadas = new List<Publicacao>();
            PublicacoesModificadas = new List<Publicacao>();
            BannersCriados = new List<Banner>();
            BannersModificados = new List<Banner>();
            ImagensUpload = new List<Imagem>();
            EmailsEnviados = new List<EmailEnviado>();
        }

        public void AtualizarNome(string nome)
        {
            Nome = nome;
        }

        public void AtualizarEmail(string email)
        {
            Email = email;
        }

        public void AtualizarTelefone(string telefone)
        {
            Telefone = telefone;
        }

        public void AtualizarCargo(string cargo)
        {
            Cargo = cargo;
        }

        public void Ativar()
        {
            Ativo = true;
        }

        public void Desativar()
        {
            Ativo = false;
        }

        public void RegistrarLogin()
        {
            DataUltimoLogin = DateTime.UtcNow;
        }
    }
}
