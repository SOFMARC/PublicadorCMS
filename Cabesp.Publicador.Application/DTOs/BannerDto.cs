namespace Cabesp.Publicador.Application.DTOs
{
    public class BannerDto
    {
        public int BannerId { get; set; }
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? LinkDestino { get; set; }
        public bool AbrirNovaAba { get; set; }
        public int Posicao { get; set; }
        public bool Ativo { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataModificacao { get; set; }

        // Relacionamentos
        public int CriadoPorUsuarioId { get; set; }
        public string CriadoPorNome { get; set; }
        public int? ModificadoPorUsuarioId { get; set; }
        public string? ModificadoPorNome { get; set; }

        // Listas relacionadas
        public List<ImagemDto> Imagens { get; set; } = new();
        public int TotalClicks { get; set; }
    }

    public class CreateBannerDto
    {
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? LinkDestino { get; set; }
        public bool AbrirNovaAba { get; set; } = true;
        public int Posicao { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
    }

    public class UpdateBannerDto
    {
        public int BannerId { get; set; }
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? LinkDestino { get; set; }
        public bool AbrirNovaAba { get; set; }
        public int Posicao { get; set; }
        public bool Ativo { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
    }

    public class BannerListDto
    {
        public int BannerId { get; set; }
        public string Titulo { get; set; }
        public string? LinkDestino { get; set; }
        public int Posicao { get; set; }
        public bool Ativo { get; set; }
        public bool EstaAtivo { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public DateTime DataCriacao { get; set; }
        public string CriadoPorNome { get; set; }
        public string? ImagemPrincipal { get; set; }
        public int TotalClicks { get; set; }
    }

    public class BannerPublicoDto
    {
        public int BannerId { get; set; }
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? LinkDestino { get; set; }
        public bool AbrirNovaAba { get; set; }
        public int Posicao { get; set; }
        public string? ImagemUrl { get; set; }
        public string? ImagemAlt { get; set; }
    }
}

