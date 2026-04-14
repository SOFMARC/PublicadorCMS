namespace Cabesp.Publicador.Application.DTOs
{
    public class EmailEnviadoDto
    {
        public int EmailEnviadoId { get; set; }
        public string Para { get; set; }
        public string? CC { get; set; }
        public string? CCO { get; set; }
        public string Assunto { get; set; }
        public string Conteudo { get; set; }
        public bool EnviarComoLink { get; set; }
        public bool Enviado { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime DataCriacao { get; set; }
        public string? ErroEnvio { get; set; }
        public int TentativasEnvio { get; set; }

        // Relacionamentos
        public int? PublicacaoId { get; set; }
        public string? PublicacaoTitulo { get; set; }
        public int EnviadoPorUsuarioId { get; set; }
        public string EnviadoPorNome { get; set; }

        // Propriedades calculadas
        public List<string> DestinatariosList { get; set; } = new();
        public List<string> CCList { get; set; } = new();
        public string StatusEnvio { get; set; }
    }

    public class CreateEmailEnviadoDto
    {
        public string Para { get; set; }
        public string? CC { get; set; }
        public string? CCO { get; set; }
        public string Assunto { get; set; }
        public string Conteudo { get; set; }
        public bool EnviarComoLink { get; set; }
        public int? PublicacaoId { get; set; }
    }

    public class EnviarEmailPublicacaoDto
    {
        public int PublicacaoId { get; set; }
        public string Para { get; set; }
        public string? CC { get; set; }
        public string? CCO { get; set; }
        public string? AssuntoPersonalizado { get; set; }
        public string? MensagemPersonalizada { get; set; }
        public bool EnviarComoLink { get; set; } = true;
    }

    public class EmailEnviadoListDto
    {
        public int EmailEnviadoId { get; set; }
        public string Para { get; set; }
        public string Assunto { get; set; }
        public bool Enviado { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime DataCriacao { get; set; }
        public string? PublicacaoTitulo { get; set; }
        public string EnviadoPorNome { get; set; }
        public string StatusEnvio { get; set; }
        public int TentativasEnvio { get; set; }
    }

    public class EmailResultDto
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public int? EmailEnviadoId { get; set; }
        public List<string> Erros { get; set; } = new();
    }
}

