using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.Controllers
{
    public class MetricasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
