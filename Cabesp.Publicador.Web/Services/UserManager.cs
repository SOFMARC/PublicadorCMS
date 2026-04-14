using Cabesp.Publicador.Domain.Entities;
using Cabesp.Publicador.Domain.Interfaces.Services;
using Cabesp.Publicador.Infra.Data.Login;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Serilog;
using System.Security.Claims;
using System.DirectoryServices.AccountManagement;

namespace Cabesp.Publicador.Web.Services
{
    public class UserManager : IUserManager
    {
        private Storage storage;

        public UserManager(Storage storage)
        {
            this.storage = storage;
        }

        public (User, string) Validate(string loginTypeCode, string identifier, string secret)
        {        

            ContextType authenticationType = ContextType.Domain;

            PrincipalContext principalContext = new PrincipalContext(authenticationType);

            bool isAuthenticated = false;
            UserPrincipal userPrincipal = null;
            try
            {
                isAuthenticated = principalContext.ValidateCredentials(identifier, secret, ContextOptions.Negotiate);

                if (isAuthenticated)
                {
                    userPrincipal = UserPrincipal.FindByIdentity(principalContext, identifier);
                }

                if (userPrincipal == null)
                    return (null, "Não existe usuario");


                if (!isAuthenticated || userPrincipal == null)
                {
                    //return new AuthenticationResult("Dados não conferem");
                    return (null, "Dados não conferem");
                }

                if (userPrincipal.IsAccountLockedOut())
                {
                    // here can be a security related discussion weather it is worth 
                    // revealing this information
                    //return new AuthenticationResult("Sua conta esta bloqueada.");
                    return (null, "Sua conta esta bloqueada");
                }

                if (userPrincipal.Enabled.HasValue && userPrincipal.Enabled.Value == false)
                {
                    // here can be a security related discussion weather it is worth 
                    // revealing this information
                    //return new AuthenticationResult("Sua conta não esta habilitada.");
                    return (null, "Sua conta não esta habilitada");

                }

                var user = this.storage.Users.FirstOrDefault(ur => ur.Matricula == userPrincipal.SamAccountName);
                if (user == null)
                    return (null, "Usuário não autorizado.");

                return (user, null);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Erro no Login");

                isAuthenticated = false;
                userPrincipal = null;
            }
            //return this.storage.Users.Find(userPrincipal.UserId);
            return (null, "Erro");
        }


        public async void SignIn(HttpContext httpContext, User user, bool isPersistent = false)
        {
            ClaimsIdentity identity = new ClaimsIdentity(this.GetUserClaims(user), CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(
              CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties() { IsPersistent = isPersistent }
            );
        }

        public async void SignOut(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        public int GetCurrentUserId(HttpContext httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated)
                return -1;

            Claim claim = httpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (claim == null)
                return -1;

            int currentUserId;

            if (!int.TryParse(claim.Value, out currentUserId))
                return -1;

            return currentUserId;
        }

        public User GetCurrentUser(HttpContext httpContext)
        {
            int currentUserId = this.GetCurrentUserId(httpContext);

            if (currentUserId == -1)
                return null;

            return this.storage.Users.Find(currentUserId);
        }

        private IEnumerable<Claim> GetUserClaims(User user)
        {
            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Name));
            claims.Add(new Claim("Matricula", user.Matricula));
            claims.AddRange(this.GetUserRoleClaims(user));
            return claims;
        }

        private IEnumerable<Claim> GetUserRoleClaims(User user)
        {
            List<Claim> claims = new List<Claim>();
            IEnumerable<int> roleIds = this.storage.UserRoles.Where(ur => ur.UserId == user.Id).Select(ur => ur.RoleId).ToList();

            if (roleIds != null)
            {
                foreach (int roleId in roleIds)
                {
                    Role role = this.storage.Roles.Find(roleId);

                    claims.Add(new Claim(ClaimTypes.Role, role.Code));
                    claims.AddRange(this.GetUserPermissionClaims(role));
                }
            }

            return claims;
        }

        private IEnumerable<Claim> GetUserPermissionClaims(Role role)
        {
            List<Claim> claims = new List<Claim>();
            IEnumerable<int> permissionIds = this.storage.RolePermissions.Where(rp => rp.RoleId == role.Id).Select(rp => rp.PermissionId).ToList();

            if (permissionIds != null)
            {
                foreach (int permissionId in permissionIds)
                {
                    Permission permission = this.storage.Permissions.Find(permissionId);

                    claims.Add(new Claim("Permission", permission.Code));
                }
            }

            return claims;
        }
    }
}
