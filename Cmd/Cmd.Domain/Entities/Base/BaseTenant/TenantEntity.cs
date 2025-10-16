namespace Cmd.Domain.Entities;

public abstract class TenantEntity:Entity,ITenantEntity
{
    public Guid? TenantId { get; set; }
    public Tenant? Tenant { get; set; }

    public void SetTenantId(Guid tenantId)
        => TenantId = tenantId;
}