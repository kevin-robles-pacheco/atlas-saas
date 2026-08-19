namespace Atlas.Application.Abstractions;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(string permissionCode, CancellationToken cancellationToken = default);
}
