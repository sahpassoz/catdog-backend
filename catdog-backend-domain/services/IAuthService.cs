using catdog_backend_domain.Dtos;

namespace catdog_backend_domain.services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken ct = default);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
        Task<UsuarioDto> GetCurrentUserAsync(int usuarioId, CancellationToken ct = default);
    }
}
