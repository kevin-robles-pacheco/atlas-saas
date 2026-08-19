namespace Atlas.Application.Abstractions;

public interface IAuditService
{
    Task WriteAsync(
        string action,
        string entityName,
        Guid? entityId,
        string? details = null,
        CancellationToken cancellationToken = default);
}
