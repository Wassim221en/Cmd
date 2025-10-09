using System.Collections.Concurrent;
using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities;
using Cmd.Persestence.Data;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Infrastructure.Services
{
    public class TenantService : ITenantService
    {
        private readonly IRepository _repository;
        private static readonly ConcurrentDictionary<string, Tenant> _cache = new();

        public TenantService(IRepository repository) 
            => _repository = repository;

        public async Task<Tenant?> GetByKeyAsync(string tenantKey)
        {
            if (string.IsNullOrWhiteSpace(tenantKey)) return null;

            if (_cache.TryGetValue(tenantKey, out var cached)) return cached;

            var tenant = await _repository.TrackingQuery<Tenant>().FirstOrDefaultAsync(t => t.TenantKey == tenantKey);
            if (tenant is not null) 
                _cache.TryAdd(tenantKey, tenant);
            return tenant;
        }
    }
}