using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Cmd.Infrastructure.Services;

public class TenantProvider:ITenantProvider
{
    private readonly IHttpContextAccessor _accessor;
    public TenantProvider(IHttpContextAccessor accessor) => _accessor = accessor;

    public Tenant? GetTenant()
    {
        return _accessor.HttpContext?.Items["Tenant"] as Tenant;
    }

    public Guid GetTenantIdOrThrow()
    {
        var t = GetTenant();
        if (t is null)
            throw new InvalidOperationException("Tenant not resolved for current request.");
        return t.Id;
    }
}