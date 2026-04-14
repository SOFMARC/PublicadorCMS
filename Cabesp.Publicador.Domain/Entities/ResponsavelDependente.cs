using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Entities
{
    public class ResponsavelDependente
    {
        public int Handle { get; set; }
        public int Perfil { get; set; }
        public int Familia { get; set; }
        public int Contrato { get; set; }
        public string Contratante { get; set; }
        public string Nome { get; set; }
        public string EstadoCivil { get; set; }
        public string RG { get; set; }
        public string OrgaoEmissor { get; set; }
        public string CPF { get; set; }
        public string NomeMae { get; set; }
        public string NomePai { get; set; }
        public string Sexo { get; set; }
        public string Plano { get; set; }
        public string EhTitular { get; set; }
        public string Idade { get; set; }
        public string Cartao { get; set; }
        public string PermiteOdonto { get; set; }
        public string PermiteReembolso { get; set; }
        public DateTime? DataCancelamento { get; set; }
    }
}
