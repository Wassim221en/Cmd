using Cmd.Application.Shared.Interfaces;
using Cmd.Infrastructure.Repositories;
using Cmd.Infrastructure.Services;
using Cmd.Persestence.Data;
using Doraemon.Domain.Identity.Jwt;
using Microsoft.Extensions.DependencyInjection;

namespace Cmd.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository, Repository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<ITenantService, TenantService>();
        return services;
    }
}