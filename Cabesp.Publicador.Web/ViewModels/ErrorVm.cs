using System;

namespace Cabesp.Publicador.Web.ViewModels
{
    public class ErrorVm
    {
        public string RequestId { get; set; }
        public Exception Excecao { get; set; }
    }
}
