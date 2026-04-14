using Cabesp.Publicador.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.ViewComponents
{
    public class TopoViewComponent : ViewComponent
    {
        private readonly IConfiguration _configuration;
        private readonly IServicoDeLogin _servicoLogin;
        public TopoViewComponent(IConfiguration configuration, IServicoDeLogin servicoLogin)
        {
            _configuration = configuration;
            _servicoLogin = servicoLogin;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.Run(() =>
            {
                ViewBag.EstaLogado = _servicoLogin.EstaLogado;
                ViewBag.NomeUsuario = _servicoLogin.Nome;
                ViewBag.LogadoComoMaster = _servicoLogin.LogadoComoMaster;
                ViewBag.Login = _servicoLogin.LogadoComoMaster ? _servicoLogin.NomeMaster : _servicoLogin.Login;
                return View();
            });
        }
    }
}
