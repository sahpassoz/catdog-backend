using System.Security.Claims;
using catdog_backend_domain.Exceptions;

namespace catdog_backend_api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var raw = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
            if (int.TryParse(raw, out var id))
            {
                return id;
            }

            throw new UnauthorizedException("Token de autenticação inválido.");
        }

        public static string GetPerfil(this ClaimsPrincipal user)
        {
            return user.FindFirstValue("perfil") ?? "Tutor(a)";
        }

        public static int? GetEntidadeId(this ClaimsPrincipal user)
        {
            var raw = user.FindFirstValue("entidadeId");
            return int.TryParse(raw, out var id) ? id : null;
        }
    }
}
