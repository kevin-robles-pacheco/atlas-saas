using Atlas.Application.Abstractions;
using Atlas.Domain.Audit;
using Atlas.Infrastructure.Persistence;

namespace Atlas.Infrastructure.Audit;

public sealed class AuditService : IAuditService
{
    private readonly AppDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public AuditService(
        AppDbContext db,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task WriteAsync(
        string action,
        string entityName,
        Guid? entityId,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog(
            action,
            entityName,
            entityId,
            _tenantContext.TenantId,
            _currentUser.UserId,
            details);

        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
