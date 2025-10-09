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
        // لو دامنه محلي (localhost) يمكن توقع tenant عبر header أو query param أثناء التطوير
        var parts = host.Split('.');
        if (parts.Length >= 3)
            return parts[0]; // tenant.example.com
        // بدائل للتطوير: host like tenant.localhost:5000 => "tenant"
        if (host.Contains("localhost") && host.Contains("-")) // مثال dev: tenant-localhost
        {
            return host.Split('-')[0];
        }
        return null;
    }
}