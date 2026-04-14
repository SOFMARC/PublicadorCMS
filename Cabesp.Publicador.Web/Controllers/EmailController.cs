using Microsoft.AspNetCore.Mvc;

namespace Cabesp.Publicador.Web.Controllers
{
    public class EmailController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
