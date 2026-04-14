using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.Controllers
{
    public class ConfiguracaoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
