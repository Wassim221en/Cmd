using Cmd.Application.Dashboard.Tenant.Commands.Add;
using Cmd.Application.Dashboard.Tenant.Queries.GetAll;
using Cmd.Application.Dashboard.Tenant.Queries.GetById;
using Doraemon.Application.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cmd.API.Controllers.DashboardControllers;
[Route("api/[controller]/[action]")]
public class TenantController : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTenantQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetAllTenantQuery.Request, OperationResponse<GetAllTenantQuery.Response>> handler)
        => Ok(await handler.HandleAsync(request));

    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] GetTenantByIdQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetTenantByIdQuery.Request, OperationResponse<GetTenantByIdQuery.Response>> handler)
        => Ok(await handler.HandleAsync(request));

    
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddTenantCommand.Request request,
        [FromServices]
        IDoRequestHandler<AddTenantCommand.Request, OperationResponse<AddTenantCommand.Response>> handler)
        => Ok(await handler.HandleAsync(request));
}