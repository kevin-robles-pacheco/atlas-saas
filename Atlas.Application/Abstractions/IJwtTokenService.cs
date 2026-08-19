namespace Atlas.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(Guid userId, string email);
}
