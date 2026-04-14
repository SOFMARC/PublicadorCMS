using Cabesp.Publicador.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cabesp.Publicador.Domain.Interfaces.Services
{
    public interface IUserManager
    {
        (User, string) Validate(string loginTypeCode, string identifier, string secret);
        void SignIn(HttpContext httpContext, User user, bool isPersistent = false);
        void SignOut(HttpContext httpContext);
        int GetCurrentUserId(HttpContext httpContext);
        User GetCurrentUser(HttpContext httpContext);
    }
}
