namespace Cmd.Domain.Entities;

public class TenantEntity:Entity
{
    public Guid TenantId { get; private set; }
    public Tenant Tenant { get; private set; }

    public void SetTenantId(Guid tenantId)
        => TenantId = tenantId;
}