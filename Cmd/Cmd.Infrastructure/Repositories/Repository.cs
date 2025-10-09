using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities;
using Cmd.Persestence.Data;
using Doraemon.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Cmd.Infrastructure.Repositories;

public class Repository:DoRepository,IRepository
{
    private readonly ITenantProvider _tenantProvider;
    public Repository(CmdDbContext context, ITenantProvider tenantProvider) : base(context)
    {
        _tenantProvider = tenantProvider;
    }

    public override Task SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        SetTenantIdOnEntities();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTenantIdOnEntities()
    {
        var tenant = _tenantProvider.GetTenant();
        if (tenant is null || tenant.Id == Guid.Empty)
            return;

        var entries = GetAllEntries()
            .Where(e => e.State == EntityState.Added);

        foreach (var entry in entries)
        {
            if (entry.Entity is TenantEntity tenantEntity)
            {
                tenantEntity.SetTenantId(tenant.Id);
                continue;
            }
            var tenantProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == nameof(TenantEntity.TenantId));
            if (tenantProp != null && (tenantProp.CurrentValue == null || (Guid)tenantProp.CurrentValue == Guid.Empty))
            {
                tenantProp.CurrentValue = tenant.Id;
            }
        }
    }
}