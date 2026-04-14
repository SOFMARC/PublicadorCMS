namespace Cabesp.Publicador.Application.DTOs
{
    public class UsuarioDto
    {
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
    }

    public class CreateUsuarioDto
    {
        public string Nome { get; set; } = string.Empty;
    }

    public class UpdateUsuarioDto
    {
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}

