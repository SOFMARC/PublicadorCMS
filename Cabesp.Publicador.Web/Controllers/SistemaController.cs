using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System;

namespace Cabesp.Publicador.Web.Controllers
{

    [Route("api/[controller]")]
    [Route("[controller]")]
    public class SistemaController : Controller
    {
        [Route("status")]
        public ActionResult<object> Status() => new { status = "200 OK", data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

        [Route("ip")]
        public ActionResult<object> Ip() => new { ip = HttpContext.Connection.RemoteIpAddress.ToString(), data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

        [Route("log")]
        public ActionResult<object> Log([FromServices] ILogger<SistemaController> logger)
        {
            var msg = $"Teste de Log";
            logger.LogTrace(msg);
            logger.LogDebug(msg);
            logger.LogInformation(msg);
            logger.LogWarning(msg);
            logger.LogError(msg);
            logger.LogCritical(msg);
            return new { status = "200 OK", data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
        }

        [Route("error")]
        public IActionResult Error() => throw new Exception($"Teste de Erro: {nameof(SistemaController)}.{nameof(Error)}");

        [Route("problem")]
        public IActionResult ProblemX() => StatusCode(503);

        [Route("badrequest")]
        public IActionResult BadRequestX() => BadRequest(); // 400

        [Route("notfound")]
        public IActionResult NotFoundX() => NotFound(); // 404

        [Route("unauthorized")]
        public IActionResult UnauthorizedX() => Unauthorized(); // 401

        [Authorize] //(AuthenticationSchemes = "cookies,oidc")
        [Route("logged"), HttpGet, HttpPost]
        public ActionResult<object> Logged() => new { status = "OK", data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

        [Authorize(AuthenticationSchemes = "Bearer")]
        [Route("loggedapi"), HttpGet, HttpPost]
        public ActionResult<object> LoggedApi() => new { status = "OK", data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

        [Authorize]
        [Route("claims")]
        public ActionResult<Dictionary<string, string>> Claims()
        {
            var claims = ControllerContext.HttpContext.User?.Claims
                .GroupBy(claim => claim.Type)
                .Select(claimGroup => new
                {
                    Type = claimGroup.Key,
                    Value = string.Join(";;", claimGroup.Select(claim => claim.Value))
                })
                .OrderBy(claim => claim.Type)
                .ToDictionary(claim => claim.Type, claim => claim.Value);
            return claims;
        }
    }
}

