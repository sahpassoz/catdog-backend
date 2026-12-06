using System.ComponentModel.DataAnnotations;

namespace catdog_backend_domain.Dtos
{
    public class EventoDto
    {
        public int Id { get; set; }
        public DateTime DataEvento { get; set; }
        public int AnimalId { get; set; }
        public string AnimalNome { get; set; } = string.Empty;
        public int TipoEventoId { get; set; }
        public string TipoEventoNome { get; set; } = string.Empty;
        public int? EntidadeId { get; set; }
        public string? EntidadeNome { get; set; }
        public string Legenda { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public int CriadoPorUsuarioId { get; set; }
        public string CriadoPorPerfil { get; set; } = string.Empty;
    }

    public class EventoCreateDto
    {
        [Required(ErrorMessage = "A data do evento é obrigatória.")]
        public DateTime DataEvento { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um pet válido.")]
        public int AnimalId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um tipo de evento válido.")]
        public int TipoEventoId { get; set; }

        public int? EntidadeId { get; set; }

        [Required(ErrorMessage = "A legenda do evento é obrigatória.")]
        [StringLength(1000, MinimumLength = 1)]
        public string Legenda { get; set; } = string.Empty;

        [StringLength(500)]
        public string? FotoUrl { get; set; }
    }

    public class EventoQueryParams
    {
        public int? AnimalId { get; set; }
        public int? TipoEventoId { get; set; }
        public int? EntidadeId { get; set; }
        public string? Busca { get; set; }
    }
}
