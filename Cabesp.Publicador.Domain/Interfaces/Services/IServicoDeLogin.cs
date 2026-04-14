using Cabesp.Publicador.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Domain.Interfaces.Services
{
    public interface IServicoDeLogin
    {
        //Dados Usuário Logado
        bool EstaLogado { get; }
        string Login { get; }
        string Nome { get; }
        string BeneficiarioCpf { get; }
        string Email { get; }

        bool PossuiPerfil(string roles);
        //Dados master
        bool LogadoComoMaster { get; }
        string NomeMaster { get; }
        string UsuarioMaster { get; }
    }
}
