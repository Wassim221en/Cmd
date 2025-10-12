using Doraemon.Application.Core.Requests;

namespace Cmd.Application.TenantDashbaord.Employee.Commands.Auth.Commands;

public class LoginEmployeeCommand
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class Response
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}