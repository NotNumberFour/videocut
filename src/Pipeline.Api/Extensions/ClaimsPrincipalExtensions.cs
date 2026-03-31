using System.Security.Claims;

namespace Pipeline.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? user.FindFirstValue("sub")
               ?? throw new UnauthorizedAccessException("Token inválido.");
        return Guid.Parse(sub);
    }

    public static Guid GetUsuarioId(this ClaimsPrincipal user) => user.GetUserId();
}
