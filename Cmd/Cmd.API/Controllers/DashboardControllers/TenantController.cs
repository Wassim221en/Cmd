using Cmd.Application.Dashboard.Tenant.Queries.GetAll;
using Cmd.Application.Dashboard.Tenant.Queries.GetById;
using Doraemon.Application.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cmd.API.Controllers.DashboardControllers;
[Route("api/[controller]")]
public class TenantController : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllTenantQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetAllTenantQuery.Request, OperationResponse<GetAllTenantQuery.Response>> handler)
        => Ok(await handler.HandleAsync(request));

    [HttpGet("GetById")]
    public async Task<IActionResult> GetById([FromQuery] GetTenantByIdQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetTenantByIdQuery.Request, OperationResponse<GetTenantByIdQuery.Response>> handler)
        => Ok(await handler.HandleAsync(request));
}