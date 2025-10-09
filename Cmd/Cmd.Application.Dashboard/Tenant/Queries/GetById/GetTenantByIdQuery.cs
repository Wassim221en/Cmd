using System.Linq.Expressions;
using Doraemon.Application.Core.Requests;

namespace Cmd.Application.Dashboard.Tenant.Queries.GetById;

public class GetTenantByIdQuery
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public Guid Id { get; set; }
    }

    public class Response
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string TenantKey { get; set; }

        public static Expression<Func<Domain.Entities.Tenant, Response>> Selector() => t => new()
        {
            Id = t.Id,
            Name=t.Name,
            TenantKey = t.TenantKey
        };
    }
}