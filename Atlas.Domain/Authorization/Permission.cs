using Atlas.Domain.Common;

namespace Atlas.Domain.Authorization;

/// <summary>
/// Permiso global del catálogo del sistema.
/// </summary>
public sealed class Permission : Entity
{
    private Permission()
    {
    }

    public Permission(string code, string description)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("El codigo de permiso es obligatorio.");

        Code = code.Trim().ToLowerInvariant();
        Description = string.IsNullOrWhiteSpace(description)
            ? Code
            : description.Trim();
    }

    public string Code { get; private set; } = default!;
    public string Description { get; private set; } = default!;
}
