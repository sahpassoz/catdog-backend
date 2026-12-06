using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using catdog_backend_domain.models;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain.services
{
    public class EntidadeService : IEntidadeService
    {
        private readonly Context _context;

        public EntidadeService(Context context)
        {
            _context = context;
        }

        public async Task<List<EntidadeDto>> ListarAsync(CancellationToken ct = default)
        {
            return await _context.Entidades
                .AsNoTracking()
                .OrderBy(e => e.Nome)
                .Select(e => new EntidadeDto
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Tipo = e.Tipo,
                    Cnpj = e.Cnpj,
                    Endereco = e.Endereco,
                    Telefone = e.Telefone
                })
                .ToListAsync(ct);
        }

        public async Task<EntidadeDto> ObterPorIdAsync(int id, CancellationToken ct = default)
        {
            var entidade = await _context.Entidades
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entidade is null)
            {
                throw new NotFoundException("Entidade parceira não encontrada.");
            }

            return ToDto(entidade);
        }

        public async Task<EntidadeDto> CriarAsync(EntidadeCreateDto dto, CancellationToken ct = default)
        {
            var entidade = new Entidade
            {
                Nome = dto.Nome.Trim(),
                Tipo = dto.Tipo.Trim(),
                Cnpj = string.IsNullOrWhiteSpace(dto.Cnpj) ? null : dto.Cnpj.Trim(),
                Endereco = string.IsNullOrWhiteSpace(dto.Endereco) ? null : dto.Endereco.Trim(),
                Telefone = string.IsNullOrWhiteSpace(dto.Telefone) ? null : dto.Telefone.Trim(),
                CriadoEm = DateTime.UtcNow
            };

            _context.Entidades.Add(entidade);
            await _context.SaveChangesAsync(ct);

            return ToDto(entidade);
        }

        private static EntidadeDto ToDto(Entidade e) => new()
        {
            Id = e.Id,
            Nome = e.Nome,
            Tipo = e.Tipo,
            Cnpj = e.Cnpj,
            Endereco = e.Endereco,
            Telefone = e.Telefone
        };
    }
}
