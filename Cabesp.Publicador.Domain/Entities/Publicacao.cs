using System;
using System.Collections.Generic;

namespace Cabesp.Publicador.Domain.Entities
{
    public class Publicacao
    {
        public int PublicacaoId { get;  set; }
        public string Titulo { get;  set; }
        public string Conteudo { get;  set; }
        public string? Resumo { get;  set; }
        public string? ImagemDestaque { get;  set; }
        public string? LinkExterno { get;  set; }
        public bool PermiteComentarios { get;  set; }
        public int Visualizacoes { get;  set; }
        public DateTime DataCriacao { get;  set; }
        public DateTime? DataPublicacao { get;  set; }
        public DateTime? DataAgendamento { get;  set; }
        public DateTime? DataModificacao { get;  set; }

        // Foreign Keys
        public int TipoPublicacaoId { get;  set; }
        public int StatusPublicacaoId { get;  set; }
        public int CriadoPorUsuarioId { get;  set; }
        public int? ModificadoPorUsuarioId { get;  set; }

        // Navigation Properties
        public virtual TipoPublicacao TipoPublicacao { get; set; }
        public virtual StatusPublicacao StatusPublicacao { get; set; }
        public virtual Usuario CriadoPor { get; set; }
        public virtual Usuario? ModificadoPor { get; set; }
        public virtual ICollection<Imagem> Imagens { get; set; }
        public virtual ICollection<EmailEnviado> EmailsEnviados { get; set; }
        public virtual ICollection<AcessoPublicacao> Acessos { get; set; }
        public virtual ICollection<ClickLink> ClicksLinks { get; set; }

        public Publicacao()
        {
            Imagens = new List<Imagem>();
            EmailsEnviados = new List<EmailEnviado>();
            Acessos = new List<AcessoPublicacao>();
            ClicksLinks = new List<ClickLink>();
        }

        public Publicacao(string titulo, string conteudo, int tipoPublicacaoId, int criadoPorUsuarioId)
        {
            Titulo = titulo;
            Conteudo = conteudo;
            TipoPublicacaoId = tipoPublicacaoId;
            CriadoPorUsuarioId = criadoPorUsuarioId;
            StatusPublicacaoId = 1; // Rascunho por padrão
            PermiteComentarios = false;
            Visualizacoes = 0;
            DataCriacao = DateTime.UtcNow;
            
            Imagens = new List<Imagem>();
            EmailsEnviados = new List<EmailEnviado>();
            Acessos = new List<AcessoPublicacao>();
            ClicksLinks = new List<ClickLink>();
        }

        public void AtualizarTitulo(string titulo)
        {
            Titulo = titulo;
            DataModificacao = DateTime.UtcNow;
        }

        public void AtualizarConteudo(string conteudo)
        {
            Conteudo = conteudo;
            DataModificacao = DateTime.UtcNow;
        }

        public void AtualizarResumo(string resumo)
        {
            Resumo = resumo;
            DataModificacao = DateTime.UtcNow;
        }

        public void DefinirImagemDestaque(string imagemDestaque)
        {
            ImagemDestaque = imagemDestaque;
            DataModificacao = DateTime.UtcNow;
        }

        public void DefinirLinkExterno(string linkExterno)
        {
            LinkExterno = linkExterno;
            DataModificacao = DateTime.UtcNow;
        }

        public void AlterarStatus(int statusPublicacaoId, int modificadoPorUsuarioId)
        {
            StatusPublicacaoId = statusPublicacaoId;
            ModificadoPorUsuarioId = modificadoPorUsuarioId;
            DataModificacao = DateTime.UtcNow;
        }

        public void Publicar(int modificadoPorUsuarioId)
        {
            StatusPublicacaoId = 2; // Publicado
            DataPublicacao = DateTime.UtcNow;
            ModificadoPorUsuarioId = modificadoPorUsuarioId;
            DataModificacao = DateTime.UtcNow;
        }

        public void Agendar(DateTime dataAgendamento, int modificadoPorUsuarioId)
        {
            StatusPublicacaoId = 3; // Agendado
            DataAgendamento = dataAgendamento;
            ModificadoPorUsuarioId = modificadoPorUsuarioId;
            DataModificacao = DateTime.UtcNow;
        }

        public void IncrementarVisualizacoes()
        {
            Visualizacoes++;
        }

        public void HabilitarComentarios()
        {
            PermiteComentarios = true;
            DataModificacao = DateTime.UtcNow;
        }

        public void DesabilitarComentarios()
        {
            PermiteComentarios = false;
            DataModificacao = DateTime.UtcNow;
        }
    }
}

