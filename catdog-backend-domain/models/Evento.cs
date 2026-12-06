namespace catdog_backend_domain.models
{
    public class Evento
    {
        public int Id { get; set; }
        public DateTime DataEvento { get; set; }
        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
        public int TipoEventoId { get; set; }
        public TipoEvento TipoEvento { get; set; } = null!;
        public int? EntidadeId { get; set; }
        public Entidade? Entidade { get; set; }
        public int CriadoPorUsuarioId { get; set; }
        public Usuario CriadoPorUsuario { get; set; } = null!;
        public string CriadoPorPerfil { get; set; } = "Tutor(a)";
        public string Legenda { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
