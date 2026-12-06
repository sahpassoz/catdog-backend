namespace catdog_backend_domain.models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = "Cão";
        public string Raca { get; set; } = string.Empty;
        public decimal Peso { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? FotoUrl { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}
