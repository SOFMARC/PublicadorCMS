using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDto>> GetAllAsync();
        Task<UsuarioDto?> GetByIdAsync(int id);
        Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto);
        Task<UsuarioDto> UpdateAsync(UpdateUsuarioDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

