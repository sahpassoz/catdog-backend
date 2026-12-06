namespace catdog_backend_domain.models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Tutor(a)";
        public string? CpfCnpj { get; set; }
        public string? AvatarUrl { get; set; }
        public int? EntidadeId { get; set; }
        public Entidade? Entidade { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public ICollection<Animal> Animais { get; set; } = new List<Animal>();
    }
}
