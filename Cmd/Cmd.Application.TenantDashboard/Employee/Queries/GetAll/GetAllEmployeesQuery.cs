using Doraemon.Application.Core.Requests;

namespace Cmd.Application.Dashbaord.Employee.Queries.GetAll;

public class GetAllEmployeesQuery
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public string ?Search { get; set; }
    }

    public class Response
    {
        public int Count { get; set; }
        public List<EmployeeRes> Employees { get; set; }
        public class EmployeeRes
        {
            public Guid Id { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public string Email { get; set; }
        }
    }
}