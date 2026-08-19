namespace Atlas.Domain.Authorization;

/// <summary>
/// Catalogo estable de permisos. No inventamos nombres por feature a medias.
/// </summary>
public static class PermissionCodes
{
    public const string CustomersRead = "customers.read";
    public const string CustomersCreate = "customers.create";
    public const string CustomersUpdate = "customers.update";
    public const string CustomersDelete = "customers.delete";

    public const string ProductsRead = "products.read";
    public const string ProductsCreate = "products.create";
    public const string ProductsUpdate = "products.update";
    public const string ProductsDelete = "products.delete";

    public const string SalesRead = "sales.read";
    public const string SalesCreate = "sales.create";
    public const string SalesCancel = "sales.cancel";

    public const string ReportsView = "reports.view";

    public const string UsersRead = "users.read";
    public const string UsersInvite = "users.invite";
    public const string UsersManage = "users.manage";

    public const string SettingsRead = "settings.read";
    public const string SettingsUpdate = "settings.update";

    public static IReadOnlyCollection<string> All { get; } =
    [
        CustomersRead, CustomersCreate, CustomersUpdate, CustomersDelete,
        ProductsRead, ProductsCreate, ProductsUpdate, ProductsDelete,
        SalesRead, SalesCreate, SalesCancel,
        ReportsView,
        UsersRead, UsersInvite, UsersManage,
        SettingsRead, SettingsUpdate
    ];
}
