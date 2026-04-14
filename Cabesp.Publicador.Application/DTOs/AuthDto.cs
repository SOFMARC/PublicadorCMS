namespace Cabesp.Publicador.Application.DTOs
{
    public class LoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UsuarioLogadoDto? Usuario { get; set; }
        public string? Token { get; set; }
    }

    public class UsuarioLogadoDto
    {
        public string Login { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BeneficiarioCpf { get; set; } = string.Empty;
        public bool EstaLogado { get; set; }
        public bool LogadoComoMaster { get; set; }
        public string? NomeMaster { get; set; }
        public string? UsuarioMaster { get; set; }
        public List<string> Perfis { get; set; } = new();
    }
}

