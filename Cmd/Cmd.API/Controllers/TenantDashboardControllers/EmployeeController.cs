using Cmd.Application.Dashbaord.Employee.Queries.GetAll;
using Cmd.Application.TenantDashbaord.Employee.Commands.Auth.Commands;
using Cmd.Application.TenantDashbaord.Employee.Commands.Add;
using Doraemon.Application.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cmd.API.Controllers.TenantDashboardControllers;

[Route("api/[controller]/[action]")]
public class EmployeeController : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllEmployeesQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetAllEmployeesQuery.Request, OperationResponse<GetAllEmployeesQuery.Response>> handler)
    => Ok(await handler.HandleAsync(request));
    
    
    [HttpPost]
    public async Task<IActionResult>Login([FromBody]LoginEmployeeCommand.Request request,
        [FromServices]
        IDoRequestHandler<LoginEmployeeCommand.Request, OperationResponse<LoginEmployeeCommand.Response>> handler)
    =>Ok(await handler.HandleAsync(request));

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddEmployeeCommand.Request request,
        [FromServices]
        IDoRequestHandler<AddEmployeeCommand.Request, OperationResponse<AddEmployeeCommand.Response>> handler)
    => Ok(await handler.HandleAsync(request));
}