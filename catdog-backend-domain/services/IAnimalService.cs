using catdog_backend_domain.Dtos;

namespace catdog_backend_domain.services
{
    public interface IAnimalService
    {
        Task<List<AnimalDto>> ListarAsync(int usuarioId, string perfil, string? busca = null, CancellationToken ct = default);
        Task<AnimalDto> ObterPorIdAsync(int id, int usuarioId, string perfil, CancellationToken ct = default);
        Task<AnimalDto> CriarAsync(AnimalCreateDto dto, int usuarioId, CancellationToken ct = default);
        Task<AnimalDto> AtualizarAsync(int id, AnimalUpdateDto dto, int usuarioId, CancellationToken ct = default);
        Task RemoverAsync(int id, int usuarioId, CancellationToken ct = default);
    }
}
