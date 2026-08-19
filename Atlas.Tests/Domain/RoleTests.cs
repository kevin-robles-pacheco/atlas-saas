using Atlas.Domain.Authorization;

namespace Atlas.Tests.Domain;

public class RoleTests
{
    [Fact]
    public void Rol_otorga_y_consulta_permisos()
    {
        var tenantId = Guid.NewGuid();
        var role = new Role(tenantId, "Vendedor");

        role.Grant(PermissionCodes.SalesCreate);
        role.Grant(PermissionCodes.SalesCreate); // no duplica

        Assert.True(role.HasPermission(PermissionCodes.SalesCreate));
        Assert.False(role.HasPermission(PermissionCodes.UsersManage));
        Assert.Single(role.PermissionCodes);
    }
}
