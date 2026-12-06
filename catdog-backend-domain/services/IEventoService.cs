using catdog_backend_domain.Dtos;

namespace catdog_backend_domain.services
{
    public interface IEventoService
    {
        Task<List<EventoDto>> ListarAsync(int usuarioId, string perfil, int? userEntidadeId, EventoQueryParams query, CancellationToken ct = default);
        Task<EventoDto> ObterPorIdAsync(int id, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default);
        Task<EventoDto> CriarAsync(EventoCreateDto dto, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default);
        Task RemoverAsync(int id, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default);
    }
}
