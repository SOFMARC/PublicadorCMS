using Microsoft.AspNetCore.Mvc;
using Cabesp.Publicador.Application.Interfaces;
using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagemController : ControllerBase
    {
        private readonly IImagemService _imagemService;
        private readonly ILogger<ImagemController> _logger;

        public ImagemController(IImagemService imagemService, ILogger<ImagemController> logger)
        {
            _imagemService = imagemService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ImagemDto>> ObterPorId(int id)
        {
            try
            {
                var imagem = await _imagemService.ObterPorIdAsync(id);

                if (imagem == null)
                    return NotFound("Imagem não encontrada");

                return Ok(imagem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter imagem {Id}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpGet("publicacao/{publicacaoId}")]
        public async Task<ActionResult<IEnumerable<ImagemDto>>> ObterPorPublicacao(int publicacaoId)
        {
            try
            {
                var imagens = await _imagemService.ObterPorPublicacaoAsync(publicacaoId);
                return Ok(imagens);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter imagens da publicação {PublicacaoId}", publicacaoId);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpGet("banner/{bannerId}")]
        public async Task<ActionResult<IEnumerable<ImagemDto>>> ObterPorBanner(int bannerId)
        {
            try
            {
                var imagens = await _imagemService.ObterPorBannerAsync(bannerId);
                return Ok(imagens);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter imagens do banner {BannerId}", bannerId);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPost("upload")]
        public async Task<ActionResult<ImagemUploadResultDto>> Upload([FromForm] ImagemUploadDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // TODO: Obter usuário logado do contexto de autenticação
                var usuarioId = 1; // Temporário

                var resultado = await _imagemService.UploadAsync(dto, usuarioId);

                if (!resultado.Sucesso)
                    return BadRequest(resultado);

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer upload de imagem");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ImagemDto>> Atualizar(int id, [FromBody] UpdateImagemDto dto)
        {
            try
            {
                if (id != dto.ImagemId)
                    return BadRequest("ID da URL não confere com o ID do objeto");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // TODO: Obter usuário logado do contexto de autenticação
                var usuarioId = 1; // Temporário

                var imagem = await _imagemService.AtualizarAsync(dto, usuarioId);

                if (imagem == null)
                    return NotFound("Imagem não encontrada");

                return Ok(imagem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar imagem {Id}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Excluir(int id)
        {
            try
            {
                // TODO: Obter usuário logado do contexto de autenticação
                var usuarioId = 1; // Temporário

                var sucesso = await _imagemService.ExcluirAsync(id, usuarioId);

                if (!sucesso)
                    return NotFound("Imagem não encontrada");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir imagem {Id}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPost("{id}/destaque")]
        public async Task<ActionResult> DefinirComoDestaque(int id)
        {
            try
            {
                // TODO: Obter usuário logado do contexto de autenticação
                var usuarioId = 1; // Temporário

                var sucesso = await _imagemService.DefinirComoDestaqueAsync(id, usuarioId);

                if (!sucesso)
                    return NotFound("Imagem não encontrada");

                return Ok(new { message = "Imagem definida como destaque" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao definir imagem {Id} como destaque", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPost("limpar-orfas")]
        public async Task<ActionResult> LimparImagensOrfas()
        {
            try
            {
                await _imagemService.LimparImagensOrfasAsync();
                return Ok(new { message = "Imagens órfãs removidas com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao limpar imagens órfãs");
                return StatusCode(500, "Erro interno do servidor");
            }
        }
    }
}

