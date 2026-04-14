using Cabesp.Publicador.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Domain.Interfaces.Services
{
    public interface ILoginService
    {
        Task<bool> LoginAsync(HttpContext httpContext, Usuario model);

        Task LogoutAsync(HttpContext httpContext);
    }
}
