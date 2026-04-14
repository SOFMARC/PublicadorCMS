using Cabesp.Publicador.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Application.DTOs
{
    public class ReciboDto
    {
        public int ReciboId { get;  set; }
        public int? PedidoId { get;  set; }
        public string Peg { get; set; }
        public string Beneficiario { get;  set; }
        public string BeneficiarioCpf { get;  set; }
        public string Prestador { get;  set; }
        public string PrestadorUf { get;  set; }
        public string PrestadorCidade { get;  set; }
        public string Recibo_ { get;  set; }
        public System.DateTime? ReciboData { get;  set; }
        public double? ReciboValor { get;  set; }
        public string Guia { get;  set; }
        public string TipoReembolso { get;  set; }
        public string Evento { get;  set; }
        public System.DateTime? DataAtendimento { get;  set; }
        public double? Sessoes { get;  set; }
        public string Autorizacao { get;  set; }
        public string Situacao { get;  set; }
        public int? ResponsavelId { get;  set; }
        public System.DateTime? DataPagamento { get;  set; }
        public string MotivoDevolucao { get;  set; }
        public string Titulo { get;  set; }
        public string BeneficiarioHandle { get;  set; }
        public string PrestadorCpfcnpj { get;  set; }
        public string PrestadorSexo { get;  set; }
        public string PrestadorNumeroConselho { get;  set; }
        public string PrestadorTipoConselho { get;  set; }
        public string Cbos { get;  set; }
        public string CbosCodigo { get;  set; }
        public string CbosHandle { get;  set; }
        public string EventoEstrutura { get;  set; }
        public string EventoHandle { get;  set; }
        public System.DateTime? DataPrevisaoPagamento { get;  set; }
        public string PrestadorHandle { get;  set; }
        public System.DateTime? Criado { get;  set; }
        public int? CriadoPor { get;  set; }
        public System.DateTime? Modificado { get;  set; }
        public int? ModificadoPor { get;  set; }
        public string SpCriadoPor { get;  set; }
        public string SpModificadoPor { get;  set; }


        public virtual System.Collections.Generic.ICollection<Sessao> Sessoes_ReciboId { get; set; }

        public virtual Pedido Pedido { get; set; }

        public virtual Usuario Usuario_CriadoPor { get; set; }

        public virtual Usuario Usuario_ModificadoPor { get; set; }


        public ReciboDto(int reciboId, int? pedidoId, string peg, string beneficiario, string beneficiarioCpf, string prestador, string prestadorUf, string prestadorCidade, string recibo_, DateTime? reciboData, double? reciboValor, string guia, string tipoReembolso, string evento, DateTime? dataAtendimento, double? sessoes, string autorizacao, string situacao, int? responsavelId, DateTime? dataPagamento, string motivoDevolucao, string titulo, string beneficiarioHandle, string prestadorCpfcnpj, string prestadorSexo, string prestadorNumeroConselho, string prestadorTipoConselho, string cbos, string cbosCodigo, string cbosHandle, string eventoEstrutura, string eventoHandle, DateTime? dataPrevisaoPagamento, string prestadorHandle, DateTime? criado, int? criadoPor, DateTime? modificado, int? modificadoPor, string spCriadoPor, string spModificadoPor)
        {
            ReciboId = reciboId;
            PedidoId = pedidoId;
            Peg = peg;
            Beneficiario = beneficiario;
            BeneficiarioCpf = beneficiarioCpf;
            Prestador = prestador;
            PrestadorUf = prestadorUf;
            PrestadorCidade = prestadorCidade;
            Recibo_ = recibo_;
            ReciboData = reciboData;
            ReciboValor = reciboValor;
            Guia = guia;
            TipoReembolso = tipoReembolso;
            Evento = evento;
            DataAtendimento = dataAtendimento;
            Sessoes = sessoes;
            Autorizacao = autorizacao;
            Situacao = situacao;
            ResponsavelId = responsavelId;
            DataPagamento = dataPagamento;
            MotivoDevolucao = motivoDevolucao;
            Titulo = titulo;
            BeneficiarioHandle = beneficiarioHandle;
            PrestadorCpfcnpj = prestadorCpfcnpj;
            PrestadorSexo = prestadorSexo;
            PrestadorNumeroConselho = prestadorNumeroConselho;
            PrestadorTipoConselho = prestadorTipoConselho;
            Cbos = cbos;
            CbosCodigo = cbosCodigo;
            CbosHandle = cbosHandle;
            EventoEstrutura = eventoEstrutura;
            EventoHandle = eventoHandle;
            DataPrevisaoPagamento = dataPrevisaoPagamento;
            PrestadorHandle = prestadorHandle;
            Criado = criado;
            CriadoPor = criadoPor;
            Modificado = modificado;
            ModificadoPor = modificadoPor;
            SpCriadoPor = spCriadoPor;
            SpModificadoPor = spModificadoPor;
        }

        protected ReciboDto()
        {
            Sessoes_ReciboId = new System.Collections.Generic.List<Sessao>();
        }

    }
}
