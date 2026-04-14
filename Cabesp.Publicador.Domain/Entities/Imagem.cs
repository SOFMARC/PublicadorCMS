using System;

namespace Cabesp.Publicador.Domain.Entities
{
    public class Imagem
    {
        public int ImagemId { get;  set; }
        public string NomeOriginal { get;  set; }
        public string NomeArquivo { get;  set; }
        public string CaminhoArquivo { get;  set; }
        public string TipoMime { get;  set; }
        public string TamanhoArquivo { get; set; }
        public long TamanhoBytes { get;  set; }
        public string? AltText { get;  set; }
        public string? Titulo { get;  set; }
        public bool EhImagemDestaque { get;  set; }
        public bool EhDestaque { get; set; }
        
        public DateTime DataUpload { get;  set; }

        // Foreign Keys
        public int? PublicacaoId { get;  set; }
        public int? BannerId { get;  set; }
        public int UploadPorUsuarioId { get;  set; }

        // Navigation Properties
        public virtual Publicacao? Publicacao { get; set; }
        public virtual Banner? Banner { get; set; }
        public virtual Usuario UploadPor { get; set; }

        public Imagem()
        {
        }

        public Imagem(string nomeOriginal, string nomeArquivo, string caminhoArquivo, 
                     string tipoMime, long tamanhoBytes, int uploadPorUsuarioId)
        {
            NomeOriginal = nomeOriginal;
            NomeArquivo = nomeArquivo;
            CaminhoArquivo = caminhoArquivo;
            TipoMime = tipoMime;
            TamanhoBytes = tamanhoBytes;
            UploadPorUsuarioId = uploadPorUsuarioId;
            EhImagemDestaque = false;
            DataUpload = DateTime.UtcNow;
        }

        public void AssociarPublicacao(int publicacaoId)
        {
            PublicacaoId = publicacaoId;
        }

        public void AssociarBanner(int bannerId)
        {
            BannerId = bannerId;
        }

        public void DefinirComoDestaque()
        {
            EhImagemDestaque = true;
        }

        public void RemoverDestaque()
        {
            EhImagemDestaque = false;
        }

        public void AtualizarAltText(string altText)
        {
            AltText = altText;
        }

        public void AtualizarTitulo(string titulo)
        {
            Titulo = titulo;
        }

        public string ObterUrlCompleta(string baseUrl)
        {
            return $"{baseUrl.TrimEnd('/')}/{CaminhoArquivo.TrimStart('/')}";
        }
    }
}

