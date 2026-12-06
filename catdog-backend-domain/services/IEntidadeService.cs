using catdog_backend_domain.Dtos;

namespace catdog_backend_domain.services
{
    public interface IEntidadeService
    {
        Task<List<EntidadeDto>> ListarAsync(CancellationToken ct = default);
        Task<EntidadeDto> ObterPorIdAsync(int id, CancellationToken ct = default);
        Task<EntidadeDto> CriarAsync(EntidadeCreateDto dto, CancellationToken ct = default);
    }
}
