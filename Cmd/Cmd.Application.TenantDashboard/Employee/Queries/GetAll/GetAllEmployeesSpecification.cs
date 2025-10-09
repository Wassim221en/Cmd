using Doraemon.Domain.Specifications;

namespace Cmd.Application.Dashbaord.Employee.Queries.GetAll;

public class GetAllEmployeesSpecification:Specification<Domain.Entities.Security.Employee>
{
    public GetAllEmployeesSpecification(GetAllEmployeesQuery.Request request)
    {
    }
}