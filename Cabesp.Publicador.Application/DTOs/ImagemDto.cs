using Microsoft.AspNetCore.Http;

namespace Cabesp.Publicador.Application.DTOs
{
    public class ImagemDto
    {
        public int ImagemId { get; set; }
        public string NomeOriginal { get; set; }
        public string NomeArquivo { get; set; }
        public string CaminhoArquivo { get; set; }
        public string TipoMime { get; set; }
        public long TamanhoBytes { get; set; }
        public string? AltText { get; set; }
        public string? Titulo { get; set; }
        public bool EhImagemDestaque { get; set; }
        public DateTime DataUpload { get; set; }

        // Relacionamentos
        public int? PublicacaoId { get; set; }
        public int? BannerId { get; set; }
        public int UploadPorUsuarioId { get; set; }
        public string UploadPorNome { get; set; }

        // Propriedades calculadas
        public string UrlCompleta { get; set; }
        public string TamanhoFormatado { get; set; }
    }

    public class CreateImagemDto
    {
        public string NomeOriginal { get; set; }
        public string NomeArquivo { get; set; }
        public string CaminhoArquivo { get; set; }
        public string TipoMime { get; set; }
        public long TamanhoBytes { get; set; }
        public string? AltText { get; set; }
        public string? Titulo { get; set; }
        public int? PublicacaoId { get; set; }
        public int? BannerId { get; set; }
    }

    public class UpdateImagemDto
    {
        public int ImagemId { get; set; }
        public string? AltText { get; set; }
        public string? Titulo { get; set; }
        public bool EhImagemDestaque { get; set; }
    }

    public class ImagemUploadDto
    {
        public IFormFile Arquivo { get; set; }
        public string? AltText { get; set; }
        public string? Titulo { get; set; }
        public int? PublicacaoId { get; set; }
        public int? BannerId { get; set; }
        public bool EhImagemDestaque { get; set; }
    }

    public class ImagemUploadResultDto
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public ImagemDto? Imagem { get; set; }
        public List<string> Erros { get; set; } = new();
    }
}

