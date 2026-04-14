using Cabesp.Publicador.Domain.Interfaces.Services;
using System;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.Extensions.Configuration;


namespace Cabesp.Publicador.Domain.Services
{
    public class ServicoDeLogin : IServicoDeLogin
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ServicoDeLogin(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            var context = _httpContextAccessor.HttpContext.User;
            if (context.Identity.IsAuthenticated)
            {
                var user = context;

                LogadoComoMaster = Convert.ToBoolean(user.Claims.FirstOrDefault(c => c.Type == "Ehmaster")?.Value);
                NomeMaster = user.Claims.FirstOrDefault(c => c.Type == "NomeMaster")?.Value;
                UsuarioMaster = user.Claims.FirstOrDefault(c => c.Type == "UsuarioMaster")?.Value;
                Nome = user.Claims.FirstOrDefault(c => c.Type == "NomeUsuario")?.Value;
                BeneficiarioCpf = user.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
                Email = user.Claims.FirstOrDefault(c => c.Type == "email")?.Value.Trim(';', ',');
            }
        }

        //Dados Usuário Logado
        public bool EstaLogado => _httpContextAccessor.HttpContext.User.Identity.IsAuthenticated;
        public string Login => _httpContextAccessor.HttpContext.User.Identity.Name;
        public string Nome { get; }
        public string BeneficiarioCpf { get; }
        public string Email { get; set; }

        public bool PossuiPerfil(string roles)
        {
            var perfis = roles.Split(',');
            var tipos = new[] { "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "role" };
            var possuiPerfil = _httpContextAccessor.HttpContext?.User?.Claims.Any(c => tipos.Contains(c.Type) && perfis.Contains(c.Value)) ?? false;
            return possuiPerfil;
        }

        //Dados master
        public bool LogadoComoMaster { get; }
        public string NomeMaster { get; }
        public string UsuarioMaster { get; }



    }
}
