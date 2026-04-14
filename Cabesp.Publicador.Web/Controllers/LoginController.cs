using Cabesp.Publicador.Domain.Entities;
using Cabesp.Publicador.Domain.Interfaces.Services;
using Cabesp.Publicador.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Web.Controllers
{
    public class LoginController : Controller
    {

        private IUserManager _userManager;

        public LoginController(IUserManager userManager)
        {
            _userManager = userManager;
        }

        [AllowAnonymous]
        public virtual IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _userManager.Validate("Email", model.Username, model.Password);
            if (user.Item1 != null)
            {
                _userManager.SignIn(HttpContext, user.Item1, false);
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", user.Item2);
            return View(model);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return Redirect("/");
        }
    }

}
