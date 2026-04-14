using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginDto loginDto);
        Task LogoutAsync();
        UsuarioLogadoDto? GetCurrentUser();
        bool IsAuthenticated();
        bool HasRole(string role);
        bool HasRoles(params string[] roles);
    }
}

