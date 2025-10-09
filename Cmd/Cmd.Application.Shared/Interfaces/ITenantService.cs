using Cmd.Domain.Entities;

namespace Cmd.Application.Shared.Interfaces;

public interface ITenantService
{
    Task<Tenant?> GetByKeyAsync(string tenantKey);
}