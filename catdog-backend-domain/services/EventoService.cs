using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using catdog_backend_domain.models;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain.services
{
    public class EventoService : IEventoService
    {
        private readonly Context _context;

        public EventoService(Context context)
        {
            _context = context;
        }

        public async Task<List<EventoDto>> ListarAsync(int usuarioId, string perfil, int? userEntidadeId, EventoQueryParams queryParams, CancellationToken ct = default)
        {
            var query = _context.Eventos
                .AsNoTracking()
                .Include(e => e.Animal)
                .Include(e => e.TipoEvento)
                .Include(e => e.Entidade)
                .AsQueryable();

            if (perfil == "Entidade Parceira")
            {
                if (!queryParams.EntidadeId.HasValue && !queryParams.AnimalId.HasValue)
                {
                    if (userEntidadeId.HasValue)
                    {
                        query = query.Where(e => e.EntidadeId == userEntidadeId.Value || e.CriadoPorUsuarioId == usuarioId);
                    }
                    else
                    {
                        query = query.Where(e => e.CriadoPorUsuarioId == usuarioId);
                    }
                }
            }
            else
            {
                query = query.Where(e => e.Animal.UsuarioId == usuarioId);
            }

            if (queryParams.AnimalId.HasValue)
            {
                query = query.Where(e => e.AnimalId == queryParams.AnimalId.Value);
            }

            if (queryParams.TipoEventoId.HasValue)
            {
                query = query.Where(e => e.TipoEventoId == queryParams.TipoEventoId.Value);
            }

            if (queryParams.EntidadeId.HasValue)
            {
                query = query.Where(e => e.EntidadeId == queryParams.EntidadeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Busca))
            {
                var termo = queryParams.Busca.Trim().ToLower();
                query = query.Where(e =>
                    e.Legenda.ToLower().Contains(termo) ||
                    e.TipoEvento.Nome.ToLower().Contains(termo) ||
                    e.Animal.Nome.ToLower().Contains(termo) ||
                    (e.Entidade != null && e.Entidade.Nome.ToLower().Contains(termo)));
            }

            return await query
                .OrderByDescending(e => e.DataEvento)
                .ThenByDescending(e => e.Id)
                .Select(e => new EventoDto
                {
                    Id = e.Id,
                    DataEvento = e.DataEvento,
                    AnimalId = e.AnimalId,
                    AnimalNome = e.Animal.Nome,
                    TipoEventoId = e.TipoEventoId,
                    TipoEventoNome = e.TipoEvento.Nome,
                    EntidadeId = e.EntidadeId,
                    EntidadeNome = e.Entidade != null ? e.Entidade.Nome : null,
                    Legenda = e.Legenda,
                    FotoUrl = e.FotoUrl,
                    CriadoPorUsuarioId = e.CriadoPorUsuarioId,
                    CriadoPorPerfil = e.CriadoPorPerfil
                })
                .ToListAsync(ct);
        }

        public async Task<EventoDto> ObterPorIdAsync(int id, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default)
        {
            var evento = await _context.Eventos
                .AsNoTracking()
                .Include(e => e.Animal)
                .Include(e => e.TipoEvento)
                .Include(e => e.Entidade)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (evento is null)
            {
                throw new NotFoundException("Evento não encontrado.");
            }

            var autorizado = evento.Animal.UsuarioId == usuarioId
                || evento.CriadoPorUsuarioId == usuarioId
                || (perfil == "Entidade Parceira" && userEntidadeId.HasValue && evento.EntidadeId == userEntidadeId.Value);

            if (!autorizado)
            {
                throw new ForbiddenException("Você não tem permissão para visualizar este evento.");
            }

            return ToDto(evento);
        }

        public async Task<EventoDto> CriarAsync(EventoCreateDto dto, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default)
        {
            var animal = await _context.Animais.FirstOrDefaultAsync(a => a.Id == dto.AnimalId, ct);
            if (animal is null)
            {
                throw new NotFoundException("Pet não encontrado.");
            }

            if (perfil != "Entidade Parceira" && animal.UsuarioId != usuarioId)
            {
                throw new ForbiddenException("Você só pode registrar eventos para seus próprios pets.");
            }

            var tipoEvento = await _context.TiposEvento.FirstOrDefaultAsync(t => t.Id == dto.TipoEventoId, ct);
            if (tipoEvento is null)
            {
                throw new NotFoundException("Tipo de evento não encontrado.");
            }

            var entidadeId = dto.EntidadeId;
            if (perfil == "Entidade Parceira" && !entidadeId.HasValue)
            {
                entidadeId = userEntidadeId;
            }

            Entidade? entidade = null;
            if (entidadeId.HasValue)
            {
                entidade = await _context.Entidades.FirstOrDefaultAsync(e => e.Id == entidadeId.Value, ct);
                if (entidade is null)
                {
                    throw new NotFoundException("Entidade parceira não encontrada.");
                }
            }

            var evento = new Evento
            {
                DataEvento = EnsureUtc(dto.DataEvento),
                AnimalId = animal.Id,
                TipoEventoId = tipoEvento.Id,
                EntidadeId = entidade?.Id,
                CriadoPorUsuarioId = usuarioId,
                CriadoPorPerfil = perfil,
                Legenda = dto.Legenda.Trim(),
                FotoUrl = string.IsNullOrWhiteSpace(dto.FotoUrl) ? null : dto.FotoUrl.Trim(),
                CriadoEm = DateTime.UtcNow
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync(ct);

            evento.Animal = animal;
            evento.TipoEvento = tipoEvento;
            evento.Entidade = entidade;

            return ToDto(evento);
        }

        public async Task RemoverAsync(int id, int usuarioId, string perfil, int? userEntidadeId, CancellationToken ct = default)
        {
            var evento = await _context.Eventos
                .Include(e => e.Animal)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (evento is null)
            {
                throw new NotFoundException("Evento não encontrado.");
            }

            var autorizado = evento.Animal.UsuarioId == usuarioId
                || evento.CriadoPorUsuarioId == usuarioId
                || (perfil == "Entidade Parceira" && userEntidadeId.HasValue && evento.EntidadeId == userEntidadeId.Value);

            if (!autorizado)
            {
                throw new ForbiddenException("Você não tem permissão para excluir este evento.");
            }

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync(ct);
        }

        private static DateTime EnsureUtc(DateTime value) =>
            value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
                : value.ToUniversalTime();

        private static EventoDto ToDto(Evento e) => new()
        {
            Id = e.Id,
            DataEvento = e.DataEvento,
            AnimalId = e.AnimalId,
            AnimalNome = e.Animal?.Nome ?? string.Empty,
            TipoEventoId = e.TipoEventoId,
            TipoEventoNome = e.TipoEvento?.Nome ?? string.Empty,
            EntidadeId = e.EntidadeId,
            EntidadeNome = e.Entidade?.Nome,
            Legenda = e.Legenda,
            FotoUrl = e.FotoUrl,
            CriadoPorUsuarioId = e.CriadoPorUsuarioId,
            CriadoPorPerfil = e.CriadoPorPerfil
        };
    }
}
