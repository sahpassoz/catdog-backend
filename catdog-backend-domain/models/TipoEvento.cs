namespace catdog_backend_domain.models
{
    public class TipoEvento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Icone { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string CorFundo { get; set; } = string.Empty;
    }
}
