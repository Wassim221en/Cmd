using Cmd.Application.Shared.Interfaces;
using Cmd.Infrastructure.Repositories;
using Cmd.Infrastructure.Services;
using Cmd.Persestence.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Cmd.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository, Repository>();
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<ITenantService, TenantService>();
        return services;
    }
}