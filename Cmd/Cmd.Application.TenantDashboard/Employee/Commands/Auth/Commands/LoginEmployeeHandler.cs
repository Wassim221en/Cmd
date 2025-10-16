using Cmd.Application.Dashbaord.Employee.Queries.GetAll;
using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities.Security;
using Cmd.Domain.Errors;
using Doraemon.Application.Core.Requests;
using Doraemon.Domain.Identity.Jwt;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.TenantDashbaord.Employee.Commands.Auth.Commands;

public class LoginEmployeeHandler:IDoRequestHandler<LoginEmployeeCommand.Request,OperationResponse<LoginEmployeeCommand.Response>>
{
    private readonly IUserRepository _userRepository;

    public LoginEmployeeHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<OperationResponse<LoginEmployeeCommand.Response>> HandleAsync(LoginEmployeeCommand.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        var employee = await _userRepository.TrackingQuery<Domain.Entities.Security.Employee>()
            .Include(e=>e.RefreshTokens)
            .Include(e=>e.UserRoles)
            .FirstOrDefaultAsync(e => e.Email == request.Email, cancellationToken: cancellationToken);
        if (employee is null)
            return OperationResponse<LoginEmployeeCommand.Response>.Fail(UserErrors.UserNotFound());
        if (!await _userRepository.CheckPassword(employee, request.Password))
            return UserErrors.InvalidEmailOrPassword();
        var token = employee.GenerateToken();
        var refreshToken = employee.GenerateRefreshToken();
        var refreshTokenHash = employee.ToRefreshTokenHash(refreshToken);
        employee.AddRefreshToken(new RefreshToken(refreshTokenHash,DateTime.UtcNow+ TimeSpan.FromDays(7)));
        _userRepository.Update(employee);
        await _userRepository.SaveChangesAsync(cancellationToken);
        return new LoginEmployeeCommand.Response
        {
            UserId = employee.Id,
            FullName = employee.FullName,
            Email = employee.Email!,
            Role = "",
            Token = token,
            RefreshToken = refreshToken
        };
    }
}