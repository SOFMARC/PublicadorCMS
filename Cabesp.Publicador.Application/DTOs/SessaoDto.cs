using Cabesp.Publicador.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Application.DTOs
{
    public class SessaoDto
    {
        public int SessaoId { get;  set; }
        public int? ReciboId { get;  set; }
        public DateTime? Data { get;  set; }
        public string Titulo { get;  set; }
        public DateTime? Criado { get;  set; }
        public int? CriadoPor { get;  set; }
        public DateTime? Modificado { get;  set; }
        public int? ModificadoPor { get;  set; }
        public string SpCriadoPor { get;  set; }
        public string SpModificadoPor { get;  set; }

        public virtual Recibo Recibo { get; set; }
        public virtual Usuario Usuario_CriadoPor { get; set; }
        public virtual Usuario Usuario_ModificadoPor { get; set; }

        public SessaoDto(int sessaoId, int? reciboId, DateTime? data, string titulo, DateTime? criado, int? criadoPor, DateTime? modificado, int? modificadoPor, string spCriadoPor, string spModificadoPor)
        {
            SessaoId = sessaoId;
            ReciboId = reciboId;
            Data = data;
            Titulo = titulo;
            Criado = criado;
            CriadoPor = criadoPor;
            Modificado = modificado;
            ModificadoPor = modificadoPor;
            SpCriadoPor = spCriadoPor;
            SpModificadoPor = spModificadoPor;
        }

        // Empty constructor for EF
        protected SessaoDto() { }
    }
}
