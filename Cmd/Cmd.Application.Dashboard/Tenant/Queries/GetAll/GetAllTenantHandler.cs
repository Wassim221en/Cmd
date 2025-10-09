using Cmd.Application.Shared.Interfaces;
using Doraemon.Application.Core.Requests;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.Dashboard.Tenant.Queries.GetAll;

public class GetAllTenantHandler:IDoRequestHandler<GetAllTenantQuery.Request,OperationResponse<GetAllTenantQuery.Response>>
{
    private readonly IRepository _repository;

    public GetAllTenantHandler(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResponse<GetAllTenantQuery.Response>> HandleAsync(GetAllTenantQuery.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        var specification = new GetAllTenantSpecification(request);
        var tenant = await _repository.Query<Domain.Entities.Tenant>()
            .Where(specification.Criteria).Select(GetAllTenantQuery.Response.TenantRes.Selector())
            .ToListAsync(cancellationToken);
        return OperationResponse<GetAllTenantQuery.Response>.Ok(new GetAllTenantQuery.Response()
        {
            Count = tenant.Count,
            Tenants = tenant
        });
    }
}