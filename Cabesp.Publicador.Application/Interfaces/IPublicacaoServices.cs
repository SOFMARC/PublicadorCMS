using Cabesp.Publicador.Application.DTOs;

namespace Cabesp.Publicador.Application.Interfaces
{
    public interface IPublicacaoService
    {
        Task<PublicacaoDto?> ObterPorIdAsync(int id);
        Task<PublicacaoDto?> ObterComDetalhesAsync(int id);
        Task<(IEnumerable<PublicacaoListDto> publicacoes, int total)> ObterPaginadasAsync(PublicacaoFiltroDto filtro);
        Task<IEnumerable<PublicacaoListDto>> ObterPublicadasAsync();
        Task<IEnumerable<PublicacaoListDto>> ObterAgendadasAsync();
        Task<IEnumerable<PublicacaoListDto>> ObterPorTipoAsync(int tipoPublicacaoId);
        Task<IEnumerable<PublicacaoListDto>> ObterPorUsuarioAsync(int usuarioId);
        Task<PublicacaoDto> CriarAsync(CreatePublicacaoDto dto, int usuarioId);
        Task<PublicacaoDto> AtualizarAsync(UpdatePublicacaoDto dto, int usuarioId);
        Task<bool> ExcluirAsync(int id, int usuarioId);
        Task<bool> PublicarAsync(int id, int usuarioId);
        Task<bool> AgendarAsync(int id, DateTime dataAgendamento, int usuarioId);
        Task<bool> DespublicarAsync(int id, int usuarioId);
        Task RegistrarAcessoAsync(RegistrarAcessoDto dto);
        Task<MetricasPublicacaoDto> ObterMetricasAsync(int publicacaoId);
    }

    public interface IBannerService
    {
        Task<BannerDto?> ObterPorIdAsync(int id);
        Task<BannerDto?> ObterComImagensAsync(int id);
        Task<IEnumerable<BannerListDto>> ObterTodosAsync();
        Task<IEnumerable<BannerPublicoDto>> ObterAtivosAsync();
        Task<BannerDto> CriarAsync(CreateBannerDto dto, int usuarioId);
        Task<BannerDto> AtualizarAsync(UpdateBannerDto dto, int usuarioId);
        Task<bool> ExcluirAsync(int id, int usuarioId);
        Task<bool> AtivarAsync(int id, int usuarioId);
        Task<bool> DesativarAsync(int id, int usuarioId);
        Task<bool> AlterarPosicaoAsync(int id, int novaPosicao, int usuarioId);
        Task RegistrarClickAsync(RegistrarClickDto dto);
    }

    public interface IImagemService
    {
        Task<ImagemDto?> ObterPorIdAsync(int id);
        Task<IEnumerable<ImagemDto>> ObterPorPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<ImagemDto>> ObterPorBannerAsync(int bannerId);
        Task<ImagemUploadResultDto> UploadAsync(ImagemUploadDto dto, int usuarioId);
        Task<ImagemDto> AtualizarAsync(UpdateImagemDto dto, int usuarioId);
        Task<bool> ExcluirAsync(int id, int usuarioId);
        Task<bool> DefinirComoDestaqueAsync(int id, int usuarioId);
        Task LimparImagensOrfasAsync();
    }

    public interface IEmailService
    {
        Task<EmailResultDto> EnviarEmailPublicacaoAsync(EnviarEmailPublicacaoDto dto, int usuarioId);
        Task<EmailEnviadoDto> CriarEmailAsync(CreateEmailEnviadoDto dto, int usuarioId);
        Task<(IEnumerable<EmailEnviadoListDto> emails, int total)> ObterEmailsPaginadosAsync(
            int pagina, int tamanhoPagina, bool? enviado = null, int? publicacaoId = null);
        Task<bool> ReenviarEmailAsync(int emailId, int usuarioId);
        Task ProcessarEmailsPendentesAsync();
    }

    public interface ITipoPublicacaoService
    {
        Task<IEnumerable<TipoPublicacaoDto>> ObterTodosAsync();
        Task<IEnumerable<TipoPublicacaoDto>> ObterAtivosAsync();
        Task<TipoPublicacaoDto?> ObterPorIdAsync(int id);
        Task<TipoPublicacaoDto> CriarAsync(CreateTipoPublicacaoDto dto);
        Task<TipoPublicacaoDto> AtualizarAsync(UpdateTipoPublicacaoDto dto);
        Task<bool> ExcluirAsync(int id);
    }

    public interface IStatusPublicacaoService
    {
        Task<IEnumerable<StatusPublicacaoDto>> ObterTodosAsync();
        Task<IEnumerable<StatusPublicacaoDto>> ObterAtivosAsync();
        Task<StatusPublicacaoDto?> ObterPorIdAsync(int id);
        Task<StatusPublicacaoDto> CriarAsync(CreateStatusPublicacaoDto dto);
        Task<StatusPublicacaoDto> AtualizarAsync(UpdateStatusPublicacaoDto dto);
        Task<bool> ExcluirAsync(int id);
    }

    public interface IMetricasService
    {
        Task<RelatorioGeralDto> ObterRelatorioGeralAsync();
        Task<MetricasPublicacaoDto> ObterMetricasPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<AcessoPorDiaDto>> ObterAcessosPorDiaAsync(int publicacaoId, int dias = 30);
        Task<IEnumerable<ClickPorLinkDto>> ObterClicksPorLinkAsync(int publicacaoId);
        Task RegistrarAcessoAsync(RegistrarAcessoDto dto);
        Task RegistrarClickAsync(RegistrarClickDto dto);
    }
}

