using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Entities
{
    public class ParametroSistema
    {
        public int ParametroSistemaId { get;  set; }
        public string Valor { get;  set; }
        public string Descricao { get;  set; }
        public System.DateTime? Modificado { get;  set; }
        public int? ModificadoPor { get;  set; }
        public string Titulo { get;  set; }
        public System.DateTime? Criado { get;  set; }
        public int? CriadoPor { get;  set; }

        public string Nome { get;  set; }
        public string SpCriadoPor { get;  set; }
        public string SpModificadoPor { get;  set; }

        public virtual Usuario Usuario_CriadoPor { get; set; } // FK_ParametroSistema_CriadoPor_Usuario_UsuarioId

        public virtual Usuario Usuario_ModificadoPor { get; set; } // FK_ParametroSistema_ModificadoPor_Usuario_UsuarioId

        public ParametroSistema() { }

        public void AtribuirValor(string valor)
        {
            this.Valor = valor;
        }

        public ParametroSistema(int parametroSistemaId, string valor, string descricao, DateTime? modificado, int? modificadoPor, string titulo, DateTime? criado, int? criadoPor, string spCriadoPor, string spModificadoPor)
        {
            ParametroSistemaId = parametroSistemaId;
            Valor = valor;
            Descricao = descricao;
            Modificado = modificado;
            ModificadoPor = modificadoPor;
            Titulo = titulo;
            Criado = criado;
            CriadoPor = criadoPor;
            SpCriadoPor = spCriadoPor;
            SpModificadoPor = spModificadoPor;
        }
    }
}
