using System.ComponentModel.DataAnnotations;

namespace catdog_backend_domain.Dtos
{
    public class EntidadeDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Cnpj { get; set; }
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
    }

    public class EntidadeCreateDto
    {
        [Required(ErrorMessage = "O nome da entidade é obrigatório.")]
        [StringLength(150, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo da entidade é obrigatório.")]
        [StringLength(100, MinimumLength = 2)]
        public string Tipo { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Cnpj { get; set; }

        [StringLength(300)]
        public string? Endereco { get; set; }

        [StringLength(40)]
        public string? Telefone { get; set; }
    }
}
