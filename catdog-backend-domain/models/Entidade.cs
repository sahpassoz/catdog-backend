namespace catdog_backend_domain.models
{
    public class Entidade
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Cnpj { get; set; }
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}
