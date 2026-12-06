using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using catdog_backend_domain.models;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain.services
{
    public class AnimalService : IAnimalService
    {
        private readonly Context _context;

        public AnimalService(Context context)
        {
            _context = context;
        }

        public async Task<List<AnimalDto>> ListarAsync(int usuarioId, string perfil, string? busca = null, CancellationToken ct = default)
        {
            var query = _context.Animais
                .AsNoTracking()
                .Include(a => a.Usuario)
                .AsQueryable();

            if (perfil != "Entidade Parceira")
            {
                query = query.Where(a => a.UsuarioId == usuarioId);
            }

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = busca.Trim().ToLower();
                query = query.Where(a =>
                    a.Nome.ToLower().Contains(termo) ||
                    a.Raca.ToLower().Contains(termo) ||
                    a.Especie.ToLower().Contains(termo) ||
                    a.Usuario.Nome.ToLower().Contains(termo));
            }

            return await query
                .OrderBy(a => a.Nome)
                .Select(a => new AnimalDto
                {
                    Id = a.Id,
                    Nome = a.Nome,
                    Especie = a.Especie,
                    Raca = a.Raca,
                    Peso = a.Peso,
                    DataNascimento = a.DataNascimento,
                    FotoUrl = a.FotoUrl,
                    UsuarioId = a.UsuarioId,
                    TutorNome = a.Usuario.Nome
                })
                .ToListAsync(ct);
        }

        public async Task<AnimalDto> ObterPorIdAsync(int id, int usuarioId, string perfil, CancellationToken ct = default)
        {
            var animal = await _context.Animais
                .AsNoTracking()
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (animal is null)
            {
                throw new NotFoundException("Pet não encontrado.");
            }

            if (perfil != "Entidade Parceira" && animal.UsuarioId != usuarioId)
            {
                throw new ForbiddenException("Você não tem permissão para visualizar este pet.");
            }

            return ToDto(animal);
        }

        public async Task<AnimalDto> CriarAsync(AnimalCreateDto dto, int usuarioId, CancellationToken ct = default)
        {
            var tutor = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId, ct);
            if (tutor is null)
            {
                throw new UnauthorizedException("Tutor não encontrado.");
            }

            var animal = new Animal
            {
                Nome = dto.Nome.Trim(),
                Especie = dto.Especie.Trim(),
                Raca = dto.Raca.Trim(),
                Peso = dto.Peso,
                DataNascimento = EnsureUtc(dto.DataNascimento),
                FotoUrl = string.IsNullOrWhiteSpace(dto.FotoUrl) ? null : dto.FotoUrl.Trim(),
                UsuarioId = usuarioId,
                CriadoEm = DateTime.UtcNow
            };

            _context.Animais.Add(animal);
            await _context.SaveChangesAsync(ct);

            animal.Usuario = tutor;
            return ToDto(animal);
        }

        public async Task<AnimalDto> AtualizarAsync(int id, AnimalUpdateDto dto, int usuarioId, CancellationToken ct = default)
        {
            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (animal is null)
            {
                throw new NotFoundException("Pet não encontrado.");
            }

            if (animal.UsuarioId != usuarioId)
            {
                throw new ForbiddenException("Você só pode editar seus próprios pets.");
            }

            animal.Nome = dto.Nome.Trim();
            animal.Especie = dto.Especie.Trim();
            animal.Raca = dto.Raca.Trim();
            animal.Peso = dto.Peso;
            animal.DataNascimento = EnsureUtc(dto.DataNascimento);
            animal.FotoUrl = string.IsNullOrWhiteSpace(dto.FotoUrl) ? null : dto.FotoUrl.Trim();

            await _context.SaveChangesAsync(ct);
            return ToDto(animal);
        }

        public async Task RemoverAsync(int id, int usuarioId, CancellationToken ct = default)
        {
            var animal = await _context.Animais.FirstOrDefaultAsync(a => a.Id == id, ct);
            if (animal is null)
            {
                throw new NotFoundException("Pet não encontrado.");
            }

            if (animal.UsuarioId != usuarioId)
            {
                throw new ForbiddenException("Você só pode excluir seus próprios pets.");
            }

            _context.Animais.Remove(animal);
            await _context.SaveChangesAsync(ct);
        }

        private static DateTime EnsureUtc(DateTime value) =>
            value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
                : value.ToUniversalTime();

        private static AnimalDto ToDto(Animal a) => new()
        {
            Id = a.Id,
            Nome = a.Nome,
            Especie = a.Especie,
            Raca = a.Raca,
            Peso = a.Peso,
            DataNascimento = a.DataNascimento,
            FotoUrl = a.FotoUrl,
            UsuarioId = a.UsuarioId,
            TutorNome = a.Usuario?.Nome ?? string.Empty
        };
    }
}
