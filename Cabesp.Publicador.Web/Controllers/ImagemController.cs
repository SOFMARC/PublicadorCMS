using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.Controllers
{
    public class ImagemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
