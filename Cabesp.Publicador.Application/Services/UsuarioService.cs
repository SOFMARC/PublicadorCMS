using AutoMapper;
using Cabesp.Publicador.Application.DTOs;
using Cabesp.Publicador.Application.Interfaces;
using Cabesp.Publicador.Domain.Entities;
using Cabesp.Publicador.Domain.Interfaces.Repository;
using Microsoft.Extensions.Logging;

namespace Cabesp.Publicador.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UsuarioService> _logger;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IMapper mapper,
            ILogger<UsuarioService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Buscando todos os usuários");
                var usuarios = await _usuarioRepository.GetAllAsync();
                return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os usuários");
                throw;
            }
        }

        public async Task<UsuarioDto?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Buscando usuário por ID: {UsuarioId}", id);
                var usuario = await _usuarioRepository.GetByIdAsync(id);
                return usuario != null ? _mapper.Map<UsuarioDto>(usuario) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuário por ID: {UsuarioId}", id);
                throw;
            }
        }

        public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto)
        {
            try
            {
                _logger.LogInformation("Criando novo usuário: {Nome}", createDto.Nome);
                
                var usuario = _mapper.Map<Usuario>(createDto);
                var usuarioCriado = await _usuarioRepository.AddAsync(usuario);
                
                _logger.LogInformation("Usuário criado com sucesso. ID: {UsuarioId}", usuarioCriado.UsuarioId);
                return _mapper.Map<UsuarioDto>(usuarioCriado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar usuário: {Nome}", createDto.Nome);
                throw;
            }
        }

        public async Task<UsuarioDto> UpdateAsync(UpdateUsuarioDto updateDto)
        {
            try
            {
                _logger.LogInformation("Atualizando usuário: {UsuarioId}", updateDto.UsuarioId);
                
                var usuarioExistente = await _usuarioRepository.GetByIdAsync(updateDto.UsuarioId);
                if (usuarioExistente == null)
                {
                    throw new ArgumentException($"Usuário com ID {updateDto.UsuarioId} não encontrado");
                }

                var usuario = _mapper.Map<Usuario>(updateDto);
                var usuarioAtualizado = await _usuarioRepository.UpdateAsync(usuario);
                
                _logger.LogInformation("Usuário atualizado com sucesso: {UsuarioId}", updateDto.UsuarioId);
                return _mapper.Map<UsuarioDto>(usuarioAtualizado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar usuário: {UsuarioId}", updateDto.UsuarioId);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Excluindo usuário: {UsuarioId}", id);
                
                var usuario = await _usuarioRepository.GetByIdAsync(id);
                if (usuario == null)
                {
                    _logger.LogWarning("Usuário não encontrado para exclusão: {UsuarioId}", id);
                    return false;
                }

                await _usuarioRepository.DeleteAsync(id);
                _logger.LogInformation("Usuário excluído com sucesso: {UsuarioId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir usuário: {UsuarioId}", id);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _usuarioRepository.ExistsAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar existência do usuário: {UsuarioId}", id);
                throw;
            }
        }
    }
}

