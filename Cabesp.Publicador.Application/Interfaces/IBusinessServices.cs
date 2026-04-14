using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Interfaces
{

    public interface IParametroSistemaService
    {
        Task<IEnumerable<ParametroSistemaDto>> GetAllAsync();
        Task<ParametroSistemaDto?> GetByIdAsync(int id);
        Task<ParametroSistemaDto?> GetByNomeAsync(string nome);
        Task<ParametroSistemaDto> CreateAsync(CreateParametroSistemaDto createDto);
        Task<ParametroSistemaDto> UpdateAsync(UpdateParametroSistemaDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<string?> GetValorAsync(string nome);
        Task SetValorAsync(string nome, string valor, int usuarioId);
    }

  
}

