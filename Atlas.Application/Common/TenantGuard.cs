namespace Atlas.Application.Common;

public static class TenantGuard
{
    public static Guid RequireTenant(Abstractions.ITenantContext tenantContext)
    {
        if (tenantContext.TenantId is null || tenantContext.TenantId == Guid.Empty)
            throw new ValidationException("No hay tenant activo en el request.");

        return tenantContext.TenantId.Value;
    }

    public static Guid RequireUser(Abstractions.ICurrentUser currentUser)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedAppException("Usuario no autenticado.");

        return currentUser.UserId.Value;
    }
}
