using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.CrossCutting.Comum.Configuracoes
{
    public class AplicacaoOptions
    {
        public string Nome { get; set; }
        public Ambiente Ambiente { get; set; }
        public string ClientId { get; set; }
        public string Url { get; set; }
        public string SmtpServer { get; set; }
        public SistemasExternos SistemasExternos { get; set; }        
        public Emails Emails { get; set; }
    }
}
