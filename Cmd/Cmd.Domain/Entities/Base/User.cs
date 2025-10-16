using Cmd.Domain.Entities.Security;
using Doraemon.Domain.Primitives.Entity.Identity;
using Doraemon.Domain.Primitives.Entity.Interface;

namespace Cmd.Domain.Entities;

public class User:DoraemonUser<Guid>,ITenantEntity
{
    public Guid? TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public void SetTenantId(Guid tenantId)
        => TenantId = tenantId;
}