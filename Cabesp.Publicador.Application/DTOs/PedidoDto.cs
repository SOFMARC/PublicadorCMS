using Cabesp.Publicador.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Application.DTOs
{

    public class PedidoDto
    {
        public int PedidoId { get;  set; }
        public string Protocolo { get;  set; }
        public string Origem { get;  set; }
        public string Beneficiario { get;  set; }
        public string BeneficiarioCpf { get;  set; }
        public string BeneficiarioEmail { get;  set; }
        public string BeneficiarioCelular { get;  set; }
        public System.DateTime? Criado { get;  set; }
        public int? CriadoPor { get;  set; }
        public System.DateTime? Modificado { get;  set; }
        public int? ModificadoPor { get;  set; }
        public string SpCriadoPor { get;  set; }
        public string SpModificadoPor { get;  set; }

        public virtual System.Collections.Generic.ICollection<Recibo> Recibos { get; set; } // Recibo.FK_Recibo_PedidoId_Pedido_PedidoId
        public virtual Usuario Usuario_CriadoPor { get; set; } // FK_Pedido_CriadoPor_Usuario_UsuarioId
        public virtual Usuario Usuario_ModificadoPor { get; set; } // FK_Pedido_ModificadoPor_Usuario_UsuarioId

        public PedidoDto()
        {
            Recibos = new System.Collections.Generic.List<Recibo>();
        }

        public void AtribuirOrigem(string origem)
        {
            this.Origem = origem;
        }

        public PedidoDto(int pedidoId, string protocolo, string origem, string beneficiario, string beneficiarioCpf, string beneficiarioEmail, string beneficiarioCelular, DateTime? criado, int? criadoPor, DateTime? modificado, int? modificadoPor, string spCriadoPor, string spModificadoPor)
        {
            PedidoId = pedidoId;
            Protocolo = protocolo;
            Origem = origem;
            Beneficiario = beneficiario;
            BeneficiarioCpf = beneficiarioCpf;
            BeneficiarioEmail = beneficiarioEmail;
            BeneficiarioCelular = beneficiarioCelular;
            Criado = criado;
            CriadoPor = criadoPor;
            Modificado = modificado;
            ModificadoPor = modificadoPor;
            SpCriadoPor = spCriadoPor;
            SpModificadoPor = spModificadoPor;
        }
    }
}

