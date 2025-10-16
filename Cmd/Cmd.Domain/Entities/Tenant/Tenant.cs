using Doraemon.Domain.Primitives.Entity.Base;

namespace Cmd.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; private set; }
    public string TenantKey { get; private set; }
    public Guid? ThemeId { get; private set; }

    public Tenant(string name, string tenantKey, Guid? themeId = null)
    {
        Name = name;
        TenantKey = tenantKey;
        ThemeId = themeId;
    }

    // Parameterless constructor for EF Core
    private Tenant() { }
}