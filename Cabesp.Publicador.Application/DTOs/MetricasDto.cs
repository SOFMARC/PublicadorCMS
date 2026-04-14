namespace Cabesp.Publicador.Application.DTOs
{
    public class AcessoPublicacaoDto
    {
        public int AcessoPublicacaoId { get; set; }
        public string? IP { get; set; }
        public string? UserAgent { get; set; }
        public string? Referrer { get; set; }
        public DateTime DataAcesso { get; set; }
        public int? TempoPermananciaSeg { get; set; }
        public int PublicacaoId { get; set; }
        public string? PublicacaoTitulo { get; set; }
    }

    public class ClickLinkDto
    {
        public int ClickLinkId { get; set; }
        public string LinkUrl { get; set; }
        public string? TextoLink { get; set; }
        public string? IP { get; set; }
        public string? UserAgent { get; set; }
        public DateTime DataClick { get; set; }
        public int? PublicacaoId { get; set; }
        public int? BannerId { get; set; }
        public string? PublicacaoTitulo { get; set; }
        public string? BannerTitulo { get; set; }
        public string Dominio { get; set; }
        public bool EhLinkExterno { get; set; }
    }

    public class RegistrarAcessoDto
    {
        public int PublicacaoId { get; set; }
        public string? IP { get; set; }
        public string? UserAgent { get; set; }
        public string? Referrer { get; set; }
    }

    public class RegistrarClickDto
    {
        public string LinkUrl { get; set; }
        public string? TextoLink { get; set; }
        public string? IP { get; set; }
        public string? UserAgent { get; set; }
        public int? PublicacaoId { get; set; }
        public int? BannerId { get; set; }
    }

    public class MetricasPublicacaoDto
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public int TotalAcessos { get; set; }
        public int TotalClicks { get; set; }
        public double TempoMedioPermanencia { get; set; }
        public DateTime? UltimoAcesso { get; set; }
        public List<AcessoPorDiaDto> AcessosPorDia { get; set; } = new();
        public List<ClickPorLinkDto> ClicksPorLink { get; set; } = new();
    }

    public class AcessoPorDiaDto
    {
        public DateTime Data { get; set; }
        public int TotalAcessos { get; set; }
        public double TempoMedioPermanencia { get; set; }
    }

    public class ClickPorLinkDto
    {
        public string LinkUrl { get; set; }
        public string? TextoLink { get; set; }
        public int TotalClicks { get; set; }
        public string Dominio { get; set; }
    }

    public class RelatorioGeralDto
    {
        public int TotalPublicacoes { get; set; }
        public int TotalPublicacoesPublicadas { get; set; }
        public int TotalBanners { get; set; }
        public int TotalBannersAtivos { get; set; }
        public int TotalAcessosHoje { get; set; }
        public int TotalAcessosMes { get; set; }
        public int TotalClicksHoje { get; set; }
        public int TotalClicksMes { get; set; }
        public List<PublicacaoMaisAcessadaDto> PublicacoesMaisAcessadas { get; set; } = new();
        public List<BannerMaisClicadoDto> BannersMaisClicados { get; set; } = new();
    }

    public class PublicacaoMaisAcessadaDto
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public int TotalAcessos { get; set; }
        public DateTime? DataPublicacao { get; set; }
    }

    public class BannerMaisClicadoDto
    {
        public int BannerId { get; set; }
        public string Titulo { get; set; }
        public int TotalClicks { get; set; }
        public bool Ativo { get; set; }
    }
}

