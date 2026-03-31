using Pipeline.Domain.Entities;

namespace Pipeline.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Usuario usuario);
    Guid? ValidateToken(string token);
}
