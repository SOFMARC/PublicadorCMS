using AutoMapper;
using Cabesp.Publicador.Application.DTOs;
using Cabesp.Publicador.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Cabesp.Publicador.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthService> _logger;
        private readonly IMapper _mapper;

        public AuthService(
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuthService> logger,
            IMapper mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<LoginResultDto> LoginAsync(LoginDto loginDto)
        {
            try
            {
                _logger.LogInformation("Tentativa de login para usuário: {Username}", loginDto.Username);

                // TODO: Implementar validação de credenciais
                // Por enquanto, retorna sucesso para demonstração
                var result = new LoginResultDto
                {
                    Success = true,
                    Message = "Login realizado com sucesso",
                    Usuario = new UsuarioLogadoDto
                    {
                        Login = loginDto.Username,
                        Nome = "Usuário Teste",
                        Email = $"{loginDto.Username}@teste.com",
                        EstaLogado = true,
                        LogadoComoMaster = false,
                        Perfis = new List<string> { "Usuario" }
                    }
                };

                _logger.LogInformation("Login realizado com sucesso para usuário: {Username}", loginDto.Username);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao realizar login para usuário: {Username}", loginDto.Username);
                return new LoginResultDto
                {
                    Success = false,
                    Message = "Erro interno do servidor"
                };
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                var currentUser = GetCurrentUser();
                if (currentUser != null)
                {
                    _logger.LogInformation("Logout realizado para usuário: {Username}", currentUser.Login);
                }

                // TODO: Implementar logout
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao realizar logout");
            }
        }

        public UsuarioLogadoDto? GetCurrentUser()
        {
            try
            {
                var context = _httpContextAccessor.HttpContext?.User;
                if (context?.Identity?.IsAuthenticated != true)
                    return null;

                var user = new UsuarioLogadoDto
                {
                    EstaLogado = true,
                    Login = context.Identity.Name ?? string.Empty,
                    Nome = GetClaimValue(context, "NomeUsuario") ?? string.Empty,
                    Email = GetClaimValue(context, "email")?.Trim(';', ',') ?? string.Empty,
                    BeneficiarioCpf = GetClaimValue(context, "name") ?? string.Empty,
                    LogadoComoMaster = Convert.ToBoolean(GetClaimValue(context, "Ehmaster")),
                    NomeMaster = GetClaimValue(context, "NomeMaster"),
                    UsuarioMaster = GetClaimValue(context, "UsuarioMaster"),
                    Perfis = GetUserRoles(context)
                };

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter usuário atual");
                return null;
            }
        }

        public bool IsAuthenticated()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
        }

        public bool HasRole(string role)
        {
            if (!IsAuthenticated())
                return false;

            var user = _httpContextAccessor.HttpContext?.User;
            var roleTypes = new[] { "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "role" };
            
            return user?.Claims.Any(c => roleTypes.Contains(c.Type) && c.Value == role) == true;
        }

        public bool HasRoles(params string[] roles)
        {
            return roles.Any(HasRole);
        }

        private string? GetClaimValue(ClaimsPrincipal user, string claimType)
        {
            return user.Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
        }

        private List<string> GetUserRoles(ClaimsPrincipal user)
        {
            var roleTypes = new[] { "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "role" };
            return user.Claims
                .Where(c => roleTypes.Contains(c.Type))
                .Select(c => c.Value)
                .ToList();
        }
    }
}

