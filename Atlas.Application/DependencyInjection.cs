using Atlas.Application.Catalog;
using Atlas.Application.Customers;
using Atlas.Application.Identity;
using Atlas.Application.Sales;
using Atlas.Application.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Atlas.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<RegisterTenantHandler>();
        services.AddScoped<LoginHandler>();
        services.AddScoped<CreateCustomerHandler>();
        services.AddScoped<ListCustomersHandler>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<ListProductsHandler>();
        services.AddScoped<CreateSaleHandler>();
        services.AddScoped<ListSalesHandler>();
        return services;
    }
}
