using catdog_backend_domain.Dtos;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain.services
{
    public class TipoEventoService : ITipoEventoService
    {
        private readonly Context _context;

        public TipoEventoService(Context context)
        {
            _context = context;
        }

        public async Task<List<TipoEventoDto>> ListarAsync(CancellationToken ct = default)
        {
            return await _context.TiposEvento
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .Select(t => new TipoEventoDto
                {
                    Id = t.Id,
                    Nome = t.Nome,
                    Icone = t.Icone,
                    Cor = t.Cor,
                    CorFundo = t.CorFundo
                })
                .ToListAsync(ct);
        }
    }
}
