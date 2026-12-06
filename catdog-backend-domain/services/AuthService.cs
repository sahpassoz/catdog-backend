using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using catdog_backend_domain.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace catdog_backend_domain.services
{
    public class AuthService : IAuthService
    {
        private readonly Context _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(Context context, IPasswordHasher<Usuario> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default)
        {
            var perfil = dto.Perfil.Trim();
            if (perfil != "Tutor(a)" && perfil != "Entidade Parceira")
            {
                throw new BadRequestException("Perfil inválido. Use 'Tutor(a)' ou 'Entidade Parceira'.");
            }

            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
            var emailExiste = await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado, ct);
            if (emailExiste)
            {
                throw new ConflictException("Já existe uma conta cadastrada com este e-mail.");
            }

            int? entidadeId = null;
            if (perfil == "Entidade Parceira")
            {
                var entidade = new Entidade
                {
                    Nome = dto.Nome.Trim(),
                    Tipo = string.IsNullOrWhiteSpace(dto.TipoEntidade) ? "Serviços Pet" : dto.TipoEntidade.Trim(),
                    Cnpj = string.IsNullOrWhiteSpace(dto.CpfCnpj) ? null : dto.CpfCnpj.Trim(),
                    Endereco = string.IsNullOrWhiteSpace(dto.Endereco) ? null : dto.Endereco.Trim(),
                    Telefone = string.IsNullOrWhiteSpace(dto.Telefone) ? null : dto.Telefone.Trim(),
                    CriadoEm = DateTime.UtcNow
                };

                _context.Entidades.Add(entidade);
                await _context.SaveChangesAsync(ct);
                entidadeId = entidade.Id;
            }

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = emailNormalizado,
                Perfil = perfil,
                CpfCnpj = string.IsNullOrWhiteSpace(dto.CpfCnpj) ? null : dto.CpfCnpj.Trim(),
                EntidadeId = entidadeId,
                CriadoEm = DateTime.UtcNow
            };
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync(ct);

            return BuildAuthResponse(usuario);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
        {
            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado, ct);

            if (usuario is null)
            {
                throw new UnauthorizedException("E-mail ou senha inválidos.");
            }

            var verification = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);
            if (verification == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("E-mail ou senha inválidos.");
            }

            return BuildAuthResponse(usuario);
        }

        public async Task<UsuarioDto> GetCurrentUserAsync(int usuarioId, CancellationToken ct = default)
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == usuarioId, ct);

            if (usuario is null)
            {
                throw new UnauthorizedException("Sessão inválida ou usuário não encontrado.");
            }

            return ToDto(usuario);
        }

        private AuthResponseDto BuildAuthResponse(Usuario usuario)
        {
            var key = _configuration["Jwt:Key"] ?? "CatDogDevSecretKey_ChangeInProduction_AtLeast32Chars!";
            var issuer = _configuration["Jwt:Issuer"] ?? "CatDogApi";
            var audience = _configuration["Jwt:Audience"] ?? "CatDogFrontend";
            var expiresHours = int.TryParse(_configuration["Jwt:ExpiresHours"], out var h) && h > 0 ? h : 12;

            var expiresAt = DateTime.UtcNow.AddHours(expiresHours);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Name, usuario.Nome),
                new(ClaimTypes.Email, usuario.Email),
                new("perfil", usuario.Perfil)
            };

            if (usuario.EntidadeId.HasValue)
            {
                claims.Add(new Claim("entidadeId", usuario.EntidadeId.Value.ToString()));
            }

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt,
                Usuario = ToDto(usuario)
            };
        }

        private static UsuarioDto ToDto(Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Perfil = u.Perfil,
            CpfCnpj = u.CpfCnpj,
            AvatarUrl = u.AvatarUrl,
            EntidadeId = u.EntidadeId
        };
    }
}
