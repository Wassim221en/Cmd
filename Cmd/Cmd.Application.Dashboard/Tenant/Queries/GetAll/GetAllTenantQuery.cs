using System.Linq.Expressions;
using Doraemon.Application.Core.Requests;

namespace Cmd.Application.Dashboard.Tenant.Queries.GetAll;

public class GetAllTenantQuery
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public string Search { get; set; }
    }

    public class Response
    {
        public int Count { get; set; }
        public List<TenantRes> Tenants { get; set; }
        public class TenantRes
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public string TenantKey { get; set; }
            public static Expression<Func<Domain.Entities.Tenant, TenantRes>> Selector() => t => new()
            {
                Id = t.Id,
                Name=t.Name,
                TenantKey = t.TenantKey
            };
        }
    }
}