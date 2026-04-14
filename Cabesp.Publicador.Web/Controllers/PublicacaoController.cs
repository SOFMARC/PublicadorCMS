using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.Controllers
{
    public class PublicacaoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
