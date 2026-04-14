namespace Cabesp.Publicador.Application.DTOs
{
    public class PublicacaoDto
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public string Conteudo { get; set; }
        public string? Resumo { get; set; }
        public string? ImagemDestaque { get; set; }
        public string? LinkExterno { get; set; }
        public bool PermiteComentarios { get; set; }
        public int Visualizacoes { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataPublicacao { get; set; }
        public DateTime? DataAgendamento { get; set; }
        public DateTime? DataModificacao { get; set; }

        // Relacionamentos
        public int TipoPublicacaoId { get; set; }
        public string TipoPublicacaoNome { get; set; }
        public int StatusPublicacaoId { get; set; }
        public string StatusPublicacaoNome { get; set; }
        public int CriadoPorUsuarioId { get; set; }
        public string CriadoPorNome { get; set; }
        public int? ModificadoPorUsuarioId { get; set; }
        public string? ModificadoPorNome { get; set; }

        // Listas relacionadas
        public List<ImagemDto> Imagens { get; set; } = new();
        public List<EmailEnviadoDto> EmailsEnviados { get; set; } = new();
    }

    public class CreatePublicacaoDto
    {
        public string Titulo { get; set; }
        public string Conteudo { get; set; }
        public string? Resumo { get; set; }
        public string? LinkExterno { get; set; }
        public bool PermiteComentarios { get; set; }
        public int TipoPublicacaoId { get; set; }
        public DateTime? DataAgendamento { get; set; }
    }

    public class UpdatePublicacaoDto
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public string Conteudo { get; set; }
        public string? Resumo { get; set; }
        public string? LinkExterno { get; set; }
        public bool PermiteComentarios { get; set; }
        public int TipoPublicacaoId { get; set; }
        public DateTime? DataAgendamento { get; set; }
    }

    public class PublicarPublicacaoDto
    {
        public int PublicacaoId { get; set; }
        public DateTime? DataAgendamento { get; set; }
    }

    public class PublicacaoListDto
    {
        public int PublicacaoId { get; set; }
        public string Titulo { get; set; }
        public string? Resumo { get; set; }
        public string? ImagemDestaque { get; set; }
        public int Visualizacoes { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataPublicacao { get; set; }
        public DateTime? DataAgendamento { get; set; }
        public string TipoPublicacaoNome { get; set; }
        public string StatusPublicacaoNome { get; set; }
        public string CriadoPorNome { get; set; }
    }

    public class PublicacaoFiltroDto
    {
        public string? Titulo { get; set; }
        public int? TipoPublicacaoId { get; set; }
        public int? StatusPublicacaoId { get; set; }
        public DateTime? DataInicioPublicacao { get; set; }
        public DateTime? DataFimPublicacao { get; set; }
        public int? CriadoPorUsuarioId { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanhoPagina { get; set; } = 10;
    }
}

