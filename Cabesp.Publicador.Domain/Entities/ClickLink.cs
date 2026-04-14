using System;

namespace Cabesp.Publicador.Domain.Entities
{
    public class ClickLink
    {
        public int ClickLinkId { get;  set; }
        public int EnderecoIP { get; set; }
        
        public string LinkUrl { get;  set; }
        public string? TextoLink { get;  set; }
        public string? IP { get;  set; }
        public string? UserAgent { get;  set; }
        public DateTime DataClick { get;  set; }

        public string Link { get; set; }
        

        // Foreign Keys
        public int? PublicacaoId { get;  set; }
        public int? BannerId { get;  set; }

        // Navigation Properties
        public virtual Publicacao? Publicacao { get; set; }
        public virtual Banner? Banner { get; set; }

        public ClickLink()
        {
        }

        public ClickLink(string linkUrl, string? textoLink, string? ip, string? userAgent)
        {
            LinkUrl = linkUrl;
            TextoLink = textoLink;
            IP = ip;
            UserAgent = userAgent;
            DataClick = DateTime.UtcNow;
        }

        public void AssociarPublicacao(int publicacaoId)
        {
            PublicacaoId = publicacaoId;
        }

        public void AssociarBanner(int bannerId)
        {
            BannerId = bannerId;
        }

        public bool EhLinkExterno()
        {
            if (string.IsNullOrWhiteSpace(LinkUrl))
                return false;

            return LinkUrl.StartsWith("http://") || LinkUrl.StartsWith("https://");
        }

        public string ObterDominio()
        {
            if (!EhLinkExterno())
                return string.Empty;

            try
            {
                var uri = new Uri(LinkUrl);
                return uri.Host;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}

