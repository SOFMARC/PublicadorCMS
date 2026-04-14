using Cabesp.Publicador.Domain.Comum.Configuracoes;
using Cabesp.Publicador.Web.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Cabesp.Publicador.Web.Controllers
{

    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;
        private readonly AplicacaoOptions _options;

        public ErrorController(
            ILoggerFactory loggerFactory,
            IOptionsSnapshot<AplicacaoOptions> options)
        {
            _logger = loggerFactory.CreateLogger<ErrorController>();
            _options = options.Value;
        }

        [Route("Error/ExceptionHandler")]
        public IActionResult Error()
        {
            // https://docs.microsoft.com/en-us/aspnet/core/fundamentals/request-features
            var requestFeature = HttpContext.Features.Get<IHttpRequestFeature>();
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();

            var vm = new ErrorVm
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                Excecao = exceptionFeature?.Error,
            };

            if (vm.Excecao != null)
            {
                var sb = new StringBuilder();
                for (var inner = vm.Excecao; inner != default; inner = inner.InnerException)
                    sb.AppendLine($"--> {inner.Message} ({inner.GetType().FullName}) ");
                var mensagemComAsInternas = sb.ToString();

                var stackTrace = vm.Excecao.StackTrace;
                var palavrasChavesQueIndicamQueEhStackTraceDoMvc = new[] { "lambda_method", };
                foreach (var palavaChave in palavrasChavesQueIndicamQueEhStackTraceDoMvc)
                {
                    var posicao = stackTrace.IndexOf(palavaChave);
                    stackTrace = posicao >= 0 ? stackTrace.Substring(0, posicao) : vm.Excecao.StackTrace;
                }

                var mensagem =
$@"Erro nao tratado. RequestId: {vm.RequestId}
Mensagem:  {mensagemComAsInternas}
Pagina:    {requestFeature.RawTarget}
Login:     [{HttpContext.User.Identity.Name}]
RemoteIp:  {HttpContext.Connection.RemoteIpAddress}
UserAgent: {HttpContext.Request.Headers["User-Agent"].FirstOrDefault()}
Forms:     {(HttpContext.Request.HasFormContentType ? HttpContext.Request.Form?.Aggregate("[", (acc, x) => $"{acc}|{x.Key}:{x.Value}", acc => $"{acc}|]") : string.Empty)}
Source:    {vm.Excecao.Source}
Metodo:    {vm.Excecao.TargetSite}
Stack:     {stackTrace} (mvc stack)...
";
                _logger.LogError(mensagem);
            }

            var requisitadoAjax = HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest";
            var requisitadoApi = requestFeature.RawTarget.Split('/').Any(part => part.ToLower() == "api");

            return requisitadoAjax || requisitadoApi
                ? StatusCode(500, new { mensagem = $"Houve um erro no processamento. {(_options.Ambiente != Ambiente.Producao ? vm?.Excecao?.Message : string.Empty)}", codigo = vm.RequestId })
                : View("Error", vm) as IActionResult;
        }

        [Route("Error/{statusCode}")]
        public IActionResult StatusCodePages(string statusCode)
        {
            statusCode = statusCode ?? "500";

            var requestFeature = HttpContext.Features.Get<IHttpRequestFeature>();

            var requisitadoAjax = HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest";
            var requisitadoApi = requestFeature.RawTarget.Split('/').Any(part => part.ToLower() == "api");

            switch (statusCode)
            {
                case "401":
                case "404":
                case "503":
                    return requisitadoAjax || requisitadoApi
                        ? StatusCode(int.Parse(statusCode), new { statusCode })
                        : View(viewName: $"Error{statusCode}") as IActionResult;
                default:
                    return requisitadoAjax || requisitadoApi
                        ? StatusCode(int.Parse(statusCode), new { statusCode })
                        : View(viewName: "ErrorStatus", model: statusCode) as IActionResult;
            }
        }
    }
}

