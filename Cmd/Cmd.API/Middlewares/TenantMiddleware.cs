using Cmd.Application.Shared.Interfaces;

namespace Cmd.API.Middlewares;

public class TenantMiddleware
{
    private readonly RequestDelegate _next; 
    public TenantMiddleware(RequestDelegate next) => _next = next;  
    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        var host = context.Request.Host.Host; // e.g. store1.example.com
        var tenantKey = ExtractTenantFromHost(host);
        if (tenantKey is "SUPER_ADMIN")
        {
            await _next(context);
            return;
        }
        if (!string.IsNullOrWhiteSpace(tenantKey))
        {
            var tenant = await tenantService.GetByKeyAsync(tenantKey);
            if (tenant is not  null)
            {
                context.Items["Tenant"] = tenant;
            }
        }
        await _next(context);
    }
    private string? ExtractTenantFromHost(string host)
    {
        // افترض الشكل {tenant}.{domain}.{tld}
        var parts = host.Split('.');

        // الحالة العادية: tenant.subdomain.domain.tld
        if (parts.Length >= 3)
            return parts[0]; // tenant.example.com

        // حالة localhost أو dev environment
        if (host.Contains("localhost") && host.Contains("-"))
        {
            return host.Split('-')[0]; // مثال dev: tenant-localhost
        }
        // حالة بدون subdomain → Super Admin
        if (parts.Length == 1 || host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        {
            return "SUPER_ADMIN";
        }
        return null;
    }

}