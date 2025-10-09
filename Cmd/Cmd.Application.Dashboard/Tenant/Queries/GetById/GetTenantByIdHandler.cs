using Cmd.Application.Dashboard.Tenant.Queries.GetAll;
using Cmd.Application.Shared.Interfaces;
using Doraemon.Application.Core.Requests;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.Dashboard.Tenant.Queries.GetById;

public class GetTenantByIdHandler:IDoRequestHandler<GetTenantByIdQuery.Request, OperationResponse<GetTenantByIdQuery.Response>>
{
    private readonly IRepository _repository;

    public GetTenantByIdHandler(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResponse<GetTenantByIdQuery.Response>> HandleAsync(GetTenantByIdQuery.Request request,
        CancellationToken cancellationToken = new CancellationToken())
        => OperationResponse<GetTenantByIdQuery.Response>.Ok(await _repository.Query<Domain.Entities.Tenant>()
            .Select(GetTenantByIdQuery.Response.Selector())
            .FirstAsync(t => t.Id == request.Id, cancellationToken: cancellationToken));
}