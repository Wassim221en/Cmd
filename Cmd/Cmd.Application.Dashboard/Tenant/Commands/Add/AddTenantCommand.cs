using Doraemon.Application.Core.Requests;

namespace Cmd.Application.Dashboard.Tenant.Commands.Add;

public class AddTenantCommand
{
    public class Request:IDoRequest<OperationResponse<Response>>
    {
        public string TenantName { get; set; }
        public string TenantKey { get; set; }
        public string AdminFirstName { get; set; }
        public string AdminLastName { get; set; }
        public string AdminEmail { get; set; }
        public string AdminPhoneNumber { get; set; }
        public string AdminPassword { get; set; }
    }

    public class Response
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
        public string TenantKey { get; set; }
        public Guid AdminId { get; set; }
        public string AdminFullName { get; set; }
        public string AdminEmail { get; set; }
        public string AdminPhoneNumber { get; set; }
    }
}