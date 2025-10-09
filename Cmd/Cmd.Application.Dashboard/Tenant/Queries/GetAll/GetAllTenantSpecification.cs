using Doraemon.Domain.Specifications;

namespace Cmd.Application.Dashboard.Tenant.Queries.GetAll;

public class GetAllTenantSpecification:Specification<Domain.Entities.Tenant>
{
    public GetAllTenantSpecification(GetAllTenantQuery.Request request)
    {
        
    }
}