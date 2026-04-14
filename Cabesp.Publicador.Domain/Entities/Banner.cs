using System;
using System.Collections.Generic;

namespace Cabesp.Publicador.Domain.Entities
{
    public class Banner
    {
        public int BannerId { get;  set; }
        public string Titulo { get;  set; }
        public string? Descricao { get;  set; }
        public string? LinkDestino { get;  set; }
        public bool AbrirNovaAba { get;  set; }
        public int Posicao { get;  set; }
        public int TotalClicks { get; set; }
        public bool Ativo { get;  set; }
        public DateTime? DataInicio { get;  set; }
        public DateTime? DataFim { get;  set; }
        public DateTime DataCriacao { get;  set; }
        public DateTime? DataModificacao { get;  set; }

        // Foreign Keys
        public int CriadoPorUsuarioId { get;  set; }
        public int? ModificadoPorUsuarioId { get;  set; }

        // Navigation Properties
        public virtual Usuario CriadoPor { get; set; }
        public virtual Usuario? ModificadoPor { get; set; }
        public virtual ICollection<Imagem> Imagens { get; set; }
        public virtual ICollection<ClickLink> ClicksLinks { get; set; }

        public Banner()
        {
            Imagens = new List<Imagem>();
            ClicksLinks = new List<ClickLink>();
        }

        public Banner(string titulo, string linkDestino, int posicao, int criadoPorUsuarioId)
        {
            Titulo = titulo;
            LinkDestino = linkDestino;
            Posicao = posicao;
            CriadoPorUsuarioId = criadoPorUsuarioId;
            AbrirNovaAba = true;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;
            
            Imagens = new List<Imagem>();
            ClicksLinks = new List<ClickLink>();
        }

        public void AtualizarTitulo(string titulo)
        {
            Titulo = titulo;
            DataModificacao = DateTime.UtcNow;
        }

        public void AtualizarDescricao(string descricao)
        {
            Descricao = descricao;
            DataModificacao = DateTime.UtcNow;
        }

        public void AtualizarLinkDestino(string linkDestino)
        {
            LinkDestino = linkDestino;
            DataModificacao = DateTime.UtcNow;
        }

        public void AlterarPosicao(int posicao)
        {
            Posicao = posicao;
            DataModificacao = DateTime.UtcNow;
        }

        public void Ativar()
        {
            Ativo = true;
            DataModificacao = DateTime.UtcNow;
        }

        public void Desativar()
        {
            Ativo = false;
            DataModificacao = DateTime.UtcNow;
        }

        public void DefinirPeriodoExibicao(DateTime? dataInicio, DateTime? dataFim)
        {
            DataInicio = dataInicio;
            DataFim = dataFim;
            DataModificacao = DateTime.UtcNow;
        }

        public void ConfigurarAbertura(bool abrirNovaAba)
        {
            AbrirNovaAba = abrirNovaAba;
            DataModificacao = DateTime.UtcNow;
        }

        public bool EstaAtivo()
        {
            if (!Ativo) return false;
            
            var agora = DateTime.UtcNow;
            
            if (DataInicio.HasValue && agora < DataInicio.Value)
                return false;
                
            if (DataFim.HasValue && agora > DataFim.Value)
                return false;
                
            return true;
        }
    }
}

