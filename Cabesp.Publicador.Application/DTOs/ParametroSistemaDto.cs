namespace Cabesp.Publicador.Application.DTOs
{
    public class ParametroSistemaDto
    {
        public int ParametroSistemaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataModificacao { get; set; }
        public int CriadoPorUsuarioId { get; set; }
        public int? ModificadoPorUsuarioId { get; set; }
        public string CriadoPorUsuarioNome { get; set; } = string.Empty;
        public string? ModificadoPorUsuarioNome { get; set; }
    }

    public class CreateParametroSistemaDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int CriadoPorUsuarioId { get; set; }
    }

    public class UpdateParametroSistemaDto
    {
        public int ParametroSistemaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int ModificadoPorUsuarioId { get; set; }
    }
}

