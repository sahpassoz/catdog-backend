using System.ComponentModel.DataAnnotations;

namespace catdog_backend_domain.Dtos
{
    public class AnimalDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public decimal Peso { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? FotoUrl { get; set; }
        public int UsuarioId { get; set; }
        public string TutorNome { get; set; } = string.Empty;
    }

    public class AnimalCreateDto
    {
        [Required(ErrorMessage = "O nome do pet é obrigatório.")]
        [StringLength(120, MinimumLength = 1)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A espécie do pet é obrigatória.")]
        [StringLength(40)]
        public string Especie { get; set; } = "Cão";

        [Required(ErrorMessage = "A raça do pet é obrigatória.")]
        [StringLength(120, MinimumLength = 1)]
        public string Raca { get; set; } = string.Empty;

        [Range(0.01, 500, ErrorMessage = "O peso deve ser maior que zero e menor que 500 kg.")]
        public decimal Peso { get; set; }

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        public DateTime DataNascimento { get; set; }

        [StringLength(500)]
        public string? FotoUrl { get; set; }
    }

    public class AnimalUpdateDto : AnimalCreateDto
    {
    }
}
