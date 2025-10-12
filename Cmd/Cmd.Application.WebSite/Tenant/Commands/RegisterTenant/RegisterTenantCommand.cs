using Doraemon.Application.Core.Requests;

namespace Cmd.Application.WebSite.Tenant.Commands.RegisterTenant;

public class RegisterTenantCommand
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public string TenantName { get; set; }
        public string TenantKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class Response
    {
        public string TenantId { get; set; }
        public string TenantName { get; set; }
        public string TenantKey { get; set; }
    }
}