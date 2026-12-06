using catdog_backend_domain.Dtos;

namespace catdog_backend_domain.services
{
    public interface ITipoEventoService
    {
        Task<List<TipoEventoDto>> ListarAsync(CancellationToken ct = default);
    }
}
