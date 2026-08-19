using Atlas.Domain.Common;

namespace Atlas.Domain.Authorization;

/// <summary>
/// Rol dentro de un tenant. El "Vendedor" de Luna no es el de Mariscos.
/// </summary>
public sealed class Role : TenantEntity
{
    private readonly List<string> _permissionCodes = [];

    private Role()
    {
    }

    public Role(Guid tenantId, string name, string? description = null, bool isSystemRole = false)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del rol es obligatorio.");

        TenantId = tenantId;
        Name = name.Trim();
        Description = description?.Trim();
        IsSystemRole = isSystemRole;
    }

    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public bool IsSystemRole { get; private set; }
    public IReadOnlyCollection<string> PermissionCodes => _permissionCodes.AsReadOnly();

    public void Grant(string permissionCode)
    {
        if (string.IsNullOrWhiteSpace(permissionCode))
            throw new DomainException("El permiso es obligatorio.");

        var code = permissionCode.Trim().ToLowerInvariant();
        if (_permissionCodes.Contains(code))
            return;

        _permissionCodes.Add(code);
    }

    public void Revoke(string permissionCode)
    {
        var code = permissionCode.Trim().ToLowerInvariant();
        _permissionCodes.Remove(code);
    }

    public bool HasPermission(string permissionCode)
    {
        var code = permissionCode.Trim().ToLowerInvariant();
        return _permissionCodes.Contains(code);
    }
}
