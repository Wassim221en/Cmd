using System.Linq.Expressions;
using System.Reflection;
using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities;
using Cmd.Domain.Entities.Security;
using Doraemon.Domain.Primitives.Entity.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cmd.Persestence.Data;

public class CmdDbContext:IdentityDbContext<User,Role,Guid>
{
    private readonly ITenantProvider _tenantProvider;
    public CmdDbContext(DbContextOptions<CmdDbContext> options, ITenantProvider tenantProvider) : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public Guid CurrentTenantId => _tenantProvider?.GetTenant()?.Id ?? Guid.Empty;
    private void ApplyTenantEntityConfiguration(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(TenantEntity).IsAssignableFrom(t.ClrType));

        foreach (var et in entityTypes)
        {
            var entityTypeBuilder = modelBuilder.Entity(et.ClrType);

            if (et.GetProperties().All(p => p.Name != nameof(TenantEntity.TenantId)))
            {
                entityTypeBuilder.Property<Guid>(nameof(TenantEntity.TenantId));
            }

            var parameter = Expression.Parameter(et.ClrType, "e");
            var propertyMethod = typeof(EF).GetMethod("Property", BindingFlags.Static | BindingFlags.Public)!
                .MakeGenericMethod(typeof(Guid));
            var propertyExpression = Expression.Call(propertyMethod, parameter,
                Expression.Constant(nameof(TenantEntity.TenantId)));
            var currentTenantProperty = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
            var equalExpression = Expression.Equal(propertyExpression, currentTenantProperty);
            var lambda = Expression.Lambda(equalExpression, parameter);

            var hasQueryFilterMethod = typeof(EntityTypeBuilder)
                .GetMethods()
                .First(m => m.Name == "HasQueryFilter" && m.GetParameters().Length == 1)
                .MakeGenericMethod(et.ClrType);

            var entityGeneric = typeof(ModelBuilder).GetMethods()
                .First(m => m.Name == "Entity" && m.IsGenericMethod && m.GetParameters().Length == 0)
                .MakeGenericMethod(et.ClrType)
                .Invoke(modelBuilder, null);

            var hasQueryFilter = entityGeneric!.GetType().GetMethod("HasQueryFilter");
            hasQueryFilter!.Invoke(entityGeneric, new object[] { lambda });
        }   
    }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<RefreshToken>RefreshTokens { get; set; }
    public DbSet<Tenant>Tenants { get; set; }
}