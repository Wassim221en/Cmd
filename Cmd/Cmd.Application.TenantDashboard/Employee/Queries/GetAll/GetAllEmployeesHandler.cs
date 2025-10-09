using Cmd.Application.Shared.Interfaces;
using Doraemon.Application.Core.Requests;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.Dashbaord.Employee.Queries.GetAll;

public class GetAllEmployeesHandler:IDoRequestHandler<GetAllEmployeesQuery.Request,OperationResponse<GetAllEmployeesQuery.Response>>
{
    private readonly IRepository _repository;
    public GetAllEmployeesHandler(IRepository repository)
    {
        _repository = repository;
    }
    public async Task<OperationResponse<GetAllEmployeesQuery.Response>> HandleAsync(GetAllEmployeesQuery.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        var specification = new GetAllEmployeesSpecification(request);
        var employees = await _repository.Query<Domain.Entities.Security.Employee>()
            .Where(specification.Criteria).Select(GetAllEmployeesQuery.Response.EmployeeRes.Selector()).ToListAsync(cancellationToken);
        return OperationResponse<GetAllEmployeesQuery.Response>.Ok(new GetAllEmployeesQuery.Response()
        {
            Count = employees.Count,
            Employees = employees
        });
    }
}