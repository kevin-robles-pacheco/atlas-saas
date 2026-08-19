using Atlas.Domain.Common;
using Atlas.Domain.Tenancy;

namespace Atlas.Tests.Domain;

public class TenantTests
{
    [Fact]
    public void Crear_tenant_normaliza_slug_y_queda_activo()
    {
        var tenant = new Tenant("Panaderia Luna", " Panaderia-Luna ");

        Assert.Equal("Panaderia Luna", tenant.Name);
        Assert.Equal("panaderia-luna", tenant.Slug);
        Assert.Equal(TenantStatus.Active, tenant.Status);
        Assert.NotEqual(Guid.Empty, tenant.Id);
    }

    [Fact]
    public void Crear_tenant_sin_nombre_falla()
    {
        Assert.Throws<DomainException>(() => new Tenant(" ", "luna"));
    }

    [Fact]
    public void Suspender_cambia_estado()
    {
        var tenant = new Tenant("Mariscos del Pacifico", "mariscos");

        tenant.Suspend();

        Assert.Equal(TenantStatus.Suspended, tenant.Status);
    }
}
