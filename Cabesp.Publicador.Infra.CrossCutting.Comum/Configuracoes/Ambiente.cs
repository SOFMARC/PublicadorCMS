using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Infra.CrossCutting.Comum.Configuracoes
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
