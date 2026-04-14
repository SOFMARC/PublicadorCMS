namespace Cabesp.Publicador.Application.DTOs
{
    public class StatusPublicacaoDto
    {
        public int StatusPublicacaoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCriacao { get; set; }
    }

    public class CreateStatusPublicacaoDto
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
    }

    public class UpdateStatusPublicacaoDto
    {
        public int StatusPublicacaoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public bool Ativo { get; set; }
    }
}

