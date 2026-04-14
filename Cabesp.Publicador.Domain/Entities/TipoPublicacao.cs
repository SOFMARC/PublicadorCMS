using System;
using System.Collections.Generic;

namespace Cabesp.Publicador.Domain.Entities
{
    public class TipoPublicacao
    {
        public int TipoPublicacaoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }

        // Navigation Properties
        public virtual ICollection<Publicacao> Publicacoes { get; set; }

        public TipoPublicacao()
        {
            Publicacoes = new List<Publicacao>();
        }

        public TipoPublicacao(string nome, string descricao)
        {
            Nome = nome;
            Descricao = descricao;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;
            Publicacoes = new List<Publicacao>();
        }

        public void Ativar()
        {
            Ativo = true;
        }

        public void Desativar()
        {
            Ativo = false;
        }

        public void AtualizarDescricao(string descricao)
        {
            Descricao = descricao;
        }
    }
}

