using Cmd.Application.Shared.Interfaces;
using Doraemon.Application.Core.Requests;

namespace Cmd.Application.Dashbaord.Employee.Queries.GetAll;

public class GetAllEmployeesHandler:IDoRequestHandler<GetAllEmployeesQuery.Request,OperationResponse<GetAllEmployeesQuery.Response>>
{
    private readonly IRepository _repository;

    public GetAllEmployeesHandler(IRepository repository)
    {
        _repository = repository;
    }

    public Task<OperationResponse<GetAllEmployeesQuery.Response>> HandleAsync(GetAllEmployeesQuery.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        throw new NotImplementedException();
    }
}