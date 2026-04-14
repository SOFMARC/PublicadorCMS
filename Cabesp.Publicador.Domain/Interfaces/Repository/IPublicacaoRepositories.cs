using Cabesp.Publicador.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cabesp.Publicador.Domain.Interfaces.Repository
{
    public interface ITipoPublicacaoRepository : IBaseRepository<TipoPublicacao>
    {
        Task<IEnumerable<TipoPublicacao>> ObterTiposAtivosAsync();
        Task<TipoPublicacao?> ObterPorNomeAsync(string nome);
    }

    public interface IStatusPublicacaoRepository : IBaseRepository<StatusPublicacao>
    {
        Task<IEnumerable<StatusPublicacao>> ObterStatusAtivosAsync();
        Task<StatusPublicacao?> ObterPorNomeAsync(string nome);
    }

    public interface IPublicacaoRepository : IBaseRepository<Publicacao>
    {
        Task<IEnumerable<Publicacao>> ObterPublicacoesPublicadasAsync();
        Task<IEnumerable<Publicacao>> ObterPublicacoesAgendadasAsync();
        Task<IEnumerable<Publicacao>> ObterPublicacoesPorTipoAsync(int tipoPublicacaoId);
        Task<IEnumerable<Publicacao>> ObterPublicacoesPorStatusAsync(int statusPublicacaoId);
        Task<IEnumerable<Publicacao>> ObterPublicacoesPorUsuarioAsync(int usuarioId);
        Task<(IEnumerable<Publicacao> publicacoes, int total)> ObterPublicacoesPaginadasAsync(
            int pagina, int tamanhoPagina, string? titulo = null, int? tipoPublicacaoId = null, 
            int? statusPublicacaoId = null, DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<Publicacao?> ObterComDetalhesAsync(int id);
        Task IncrementarVisualizacoesAsync(int publicacaoId);
    }

    public interface IBannerRepository : IBaseRepository<Banner>
    {
        Task<IEnumerable<Banner>> ObterBannersAtivosAsync();
        Task<IEnumerable<Banner>> ObterBannersOrdenadosPorPosicaoAsync();
        Task<Banner?> ObterComImagensAsync(int id);
        Task<int> ObterProximaPosicaoAsync();
    }

    public interface IImagemRepository : IBaseRepository<Imagem>
    {
        Task<IEnumerable<Imagem>> ObterImagensPorPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<Imagem>> ObterImagensPorBannerAsync(int bannerId);
        Task<Imagem?> ObterImagemDestaquePorPublicacaoAsync(int publicacaoId);
        Task<Imagem?> ObterPorCaminhoAsync(string caminhoArquivo);
        Task RemoverImagensOrfasAsync();
    }

    public interface IEmailEnviadoRepository : IBaseRepository<EmailEnviado>
    {
        Task<IEnumerable<EmailEnviado>> ObterEmailsPorPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<EmailEnviado>> ObterEmailsPendentesAsync();
        Task<IEnumerable<EmailEnviado>> ObterEmailsComErroAsync();
        Task<(IEnumerable<EmailEnviado> emails, int total)> ObterEmailsPaginadosAsync(
            int pagina, int tamanhoPagina, bool? enviado = null, int? publicacaoId = null);
    }

    public interface IAcessoPublicacaoRepository : IBaseRepository<AcessoPublicacao>
    {
        Task<IEnumerable<AcessoPublicacao>> ObterAcessosPorPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<AcessoPublicacao>> ObterAcessosPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        Task<int> ContarAcessosHojeAsync();
        Task<int> ContarAcessosMesAsync();
        Task<double> ObterTempoMedioPermanenciaAsync(int publicacaoId);
        Task<Dictionary<DateTime, int>> ObterAcessosPorDiaAsync(int publicacaoId, int dias = 30);
    }

    public interface IClickLinkRepository : IBaseRepository<ClickLink>
    {
        Task<IEnumerable<ClickLink>> ObterClicksPorPublicacaoAsync(int publicacaoId);
        Task<IEnumerable<ClickLink>> ObterClicksPorBannerAsync(int bannerId);
        Task<IEnumerable<ClickLink>> ObterClicksPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        Task<int> ContarClicksHojeAsync();
        Task<int> ContarClicksMesAsync();
        Task<Dictionary<string, int>> ObterClicksPorLinkAsync(int publicacaoId);
        Task<Dictionary<string, int>> ObterClicksPorDominioAsync();
    }
}

