using Cmd.Domain.Entities;

namespace Cmd.Application.Shared.Interfaces;

public interface ITenantProvider
{
    Tenant? GetTenant();
    Guid GetTenantIdOrThrow();
}