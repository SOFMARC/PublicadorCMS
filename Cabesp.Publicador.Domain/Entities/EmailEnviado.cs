using System;
using System.Collections.Generic;
using System.Linq;

namespace Cabesp.Publicador.Domain.Entities
{
    public class EmailEnviado
    {
        public int EmailEnviadoId { get;  set; }
        public string Para { get;  set; }
        public string? CC { get;  set; }
        public string? CCO { get;  set; }
        public string Assunto { get;  set; }
        public string Corpo { get; set; }
        
        public string Conteudo { get;  set; }
        public bool EnviarComoLink { get;  set; }
        public bool Enviado { get;  set; }
        public DateTime? DataEnvio { get;  set; }
        public DateTime DataCriacao { get;  set; }
        public string MensagemErro { get; set; }
        public string CriadoPorUsuarioId { get; set; }
        public string? ErroEnvio { get;  set; }
        public string CriadoPor { get; set; }        

        public int TentativasEnvio { get;  set; }

        // Foreign Keys
        public int? PublicacaoId { get;  set; }
        public int EnviadoPorUsuarioId { get;  set; }

        // Navigation Properties
        public virtual Publicacao? Publicacao { get; set; }
        public virtual Usuario EnviadoPor { get; set; }

        public EmailEnviado()
        {
            
        }

        public EmailEnviado(string para, string assunto, string conteudo, 
                           bool enviarComoLink, int enviadoPorUsuarioId)
        {
            Para = para;
            Assunto = assunto;
            Conteudo = conteudo;
            EnviarComoLink = enviarComoLink;
            EnviadoPorUsuarioId = enviadoPorUsuarioId;
            Enviado = false;
            TentativasEnvio = 0;
            DataCriacao = DateTime.UtcNow;
        }

        public void AdicionarCC(string cc)
        {
            CC = cc;
        }

        public void AdicionarCCO(string cco)
        {
            CCO = cco;
        }

        public void AssociarPublicacao(int publicacaoId)
        {
            PublicacaoId = publicacaoId;
        }

        public void MarcarComoEnviado()
        {
            Enviado = true;
            DataEnvio = DateTime.UtcNow;
            ErroEnvio = null;
        }

        public void MarcarErroEnvio(string erro)
        {
            Enviado = false;
            ErroEnvio = erro;
            TentativasEnvio++;
        }

        public void IncrementarTentativa()
        {
            TentativasEnvio++;
        }

        public bool PodeRetentar()
        {
            return TentativasEnvio < 3 && !Enviado;
        }

        public List<string> ObterDestinatarios()
        {
            var destinatarios = new List<string>();
            
            // Adicionar destinatários principais
            if (!string.IsNullOrWhiteSpace(Para))
            {
                destinatarios.AddRange(Para.Split(';', ',')
                    .Select(email => email.Trim())
                    .Where(email => !string.IsNullOrWhiteSpace(email)));
            }
            
            return destinatarios;
        }

        public List<string> ObterDestinatariosCC()
        {
            var destinatarios = new List<string>();
            
            if (!string.IsNullOrWhiteSpace(CC))
            {
                destinatarios.AddRange(CC.Split(';', ',')
                    .Select(email => email.Trim())
                    .Where(email => !string.IsNullOrWhiteSpace(email)));
            }
            
            return destinatarios;
        }
    }
}

