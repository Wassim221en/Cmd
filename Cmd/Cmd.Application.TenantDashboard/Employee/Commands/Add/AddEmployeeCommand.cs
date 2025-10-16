using Doraemon.Application.Core.Requests;

namespace Cmd.Application.TenantDashbaord.Employee.Commands.Add;

public class AddEmployeeCommand
{
    public class Request : IDoRequest<OperationResponse<Response>>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
    }

    public class Response
    {
        public Guid EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
