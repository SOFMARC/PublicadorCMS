namespace Cabesp.Publicador.Application.DTOs
{
    public class TipoPublicacaoDto
    {
        public int TipoPublicacaoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }
    }

    public class CreateTipoPublicacaoDto
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
    }

    public class UpdateTipoPublicacaoDto
    {
        public int TipoPublicacaoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
    }
}

