using System;

namespace Cabesp.Publicador.Domain.Entities
{
    public class AcessoPublicacao
    {
        public int AcessoPublicacaoId { get;  set; }
        public string? IP { get;  set; }
        public string? UserAgent { get;  set; }
        public string EnderecoIP { get; set; }
        
        public string? Referrer { get;  set; }
        public DateTime DataAcesso { get;  set; }
        public int? TempoPermananciaSeg { get;  set; }

        // Foreign Keys
        public int PublicacaoId { get;  set; }

        // Navigation Properties
        public virtual Publicacao Publicacao { get; set; }

        public AcessoPublicacao()
        {
        }

        public AcessoPublicacao(int publicacaoId, string? ip, string? userAgent, string? referrer)
        {
            PublicacaoId = publicacaoId;
            IP = ip;
            UserAgent = userAgent;
            Referrer = referrer;
            DataAcesso = DateTime.UtcNow;
        }

        public void RegistrarSaida()
        {
            if (!TempoPermananciaSeg.HasValue)
            {
                var tempoDecorrido = DateTime.UtcNow - DataAcesso;
                TempoPermananciaSeg = (int)tempoDecorrido.TotalSeconds;
            }
        }

        public void DefinirTempoPermanencia(int segundos)
        {
            TempoPermananciaSeg = segundos;
        }
    }
}

