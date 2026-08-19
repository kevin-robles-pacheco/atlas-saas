using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Identity;

public sealed record LoginCommand(string Email, string Password);

public sealed record TenantMembershipDto(Guid TenantId, string Name, string Slug, string Status);

public sealed record LoginResult(
    string AccessToken,
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<TenantMembershipDto> Tenants);

public sealed class LoginHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;
    private readonly IAuditService _audit;

    public LoginHandler(
        IAppDbContext db,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwt,
        IAuditService audit)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
        _audit = audit;
    }

    public async Task<LoginResult> Handle(LoginCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash) || !user.IsActive)
            throw new UnauthorizedAppException("Credenciales invalidas.");

        var memberships = await _db.TenantUsers
            .IgnoreQueryFilters()
            .Where(x => x.UserId == user.Id && x.Status == TenantUserStatus.Active)
            .Join(
                _db.Tenants.Where(t => t.Status == TenantStatus.Active),
                tu => tu.TenantId,
                t => t.Id,
                (tu, t) => new TenantMembershipDto(t.Id, t.Name, t.Slug, t.Status.ToString()))
            .ToListAsync(ct);

        var token = _jwt.CreateToken(user.Id, user.Email);

        await _audit.WriteAsync(
            "user.login",
            "User",
            user.Id,
            $"email={user.Email};tenants={memberships.Count}",
            ct);

        return new LoginResult(token, user.Id, user.Email, user.FullName, memberships);
    }
}
