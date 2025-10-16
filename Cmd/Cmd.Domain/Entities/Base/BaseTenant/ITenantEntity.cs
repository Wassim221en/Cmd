namespace Cmd.Domain.Entities;

public interface ITenantEntity
{
    public Guid? TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    void SetTenantId(Guid tenantId);
}