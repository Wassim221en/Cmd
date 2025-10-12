using Cmd.Application.Dashbaord.Employee.Queries.GetAll;
using Cmd.Application.TenantDashbaord.Employee.Commands.Auth.Commands;
using Doraemon.Application.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cmd.API.Controllers.TenantDashboardControllers;

[Route("api/[controller]")]
public class EmployeeController : Controller
{
    [HttpGet(Name = "GetAll")]
    public async Task<IActionResult> GetAll([FromQuery] GetAllEmployeesQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetAllEmployeesQuery.Request, OperationResponse<GetAllEmployeesQuery.Response>> handler)
    => Ok(await handler.HandleAsync(request));
    
    [HttpPost(Name = "Login")]
    public async Task<IActionResult>Login([FromBody]LoginEmployeeCommand.Request request,
        [FromServices]
        IDoRequestHandler<LoginEmployeeCommand.Request, OperationResponse<LoginEmployeeCommand.Response>> handler)
    =>Ok(await handler.HandleAsync(request));
}