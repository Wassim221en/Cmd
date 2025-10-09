using Cmd.Application.Dashbaord.Employee.Queries.GetAll;
using Doraemon.Application.Core.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cmd.API.Controllers.TenantDashboardControllers;

[Route("api/[controller]")]
public class EmployeeController : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllEmployeesQuery.Request request,
        [FromServices]
        IDoRequestHandler<GetAllEmployeesQuery.Request, OperationResponse<GetAllEmployeesQuery.Response>> handler)
    => Ok(await handler.HandleAsync(request));
}