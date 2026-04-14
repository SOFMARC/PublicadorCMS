using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Comum.Configuracoes
{
    public enum Ambiente
    {
        Reservado = 0,

        Localhost,
        Desenv,
        Homolog,
        Espelho,
        Producao,
    }
}
